using Edenlab.Creatio.EntityFramework.Extensions;
using Edenlab.Creatio.EntityFramework.Naming;
using Edenlab.Creatio.Process.Extensions;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.AspNet.Extensions;
using Edenlab.Creatio.Web.AspNet.GraphQL.Extensions;
using Edenlab.Creatio.Web.Extensions;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Api;
using Expertus.Creatio.Api.Extensions;
using Expertus.Creatio.Core;
using Expertus.Creatio.Core.Jobs;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities.GraphQL;
using Expertus.Creatio.Infrastructure;
using Expertus.Creatio.Infrastructure.Persistence;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NLog;
using System;
using System.Globalization;
using Terrasoft.Core;

namespace Expertus.Creatio.Bootstrap.Files;

public class Startup(AppConnection appConnection, IConfiguration configuration) : AspNetStartup(appConnection, configuration)
{
    public override void ConfigureServices(IServiceCollection services)
    {
        base.ConfigureServices(services);

        services.AddExpertusLogging(Configuration, AppConnection);
        services.AddControllers(typeof(IApiAssemblyMarker));
        services.AddDbContext<IDbContext, ExpertusDbContext>(options =>
        {
            options.AddEntities<IDataAssemblyMarker>();
            options.AddInterceptors<ICoreAssemblyMarker>();
            options.AddMappings<Data.Entities.Mapping.EntityMappingCollection>();
        });
        services.AddDbContextWarmup();
        services.AddIdentities();
        services.AddFiles();
        services.AddRedisCache(Configuration);
        services.AddRedisLock();

        services.AddCreatioFeatureManagement(Configuration);

        services.AddEntityCodeGen<IDataAssemblyMarker>(EntityNamingStrategy.SnakeCase);

        services.AddLocalizations(options =>
        {
            options.AddCultures(
                CultureInfo.GetCultureInfo("en-US"),
                CultureInfo.GetCultureInfo("uk-UA"));
            options.FromJson();
        });

        services
            .AddCreatioGraphQL()
            .RegisterDbContext()
            .AddQueryType<GraphQLQuery>()
            .AddMutationType<GraphQLMutation>();

        services.AddMediatR(typeof(ICoreAssemblyMarker));
        services.AddValidation();
        services.AddAutoMapper(
            typeof(Startup),
            typeof(ICoreAssemblyMarker),
            typeof(IApiAssemblyMarker));
        services.AddExpertusMassTransit(Configuration);

        services.AddQuartzScheduler(opt =>
        {
            opt.UsePostgreSql(Configuration.GetConnectionString("db"));
            opt.AddJobs<ICoreAssemblyMarker>();

            var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
            opt.AddCronJob<ProcessId3AutoLoginJob>("0 15 1 ? * * *", timeZone);
            opt.AddCronJob<ClearErrorQueue1CLogsJob>("0 0 1 ? * * *", timeZone);
            opt.AddCronJob<ClearBaseLogsJob>("0 10 1 ? * * *", timeZone);
            opt.AddCronJob<ClearSTLogsJob>("0 15 1 ? * * *", timeZone);
        });

        services.AddRepositories();
        services.AddDomainServices();
        services.AddEsputnik();
        services.AddId3();
        services.AddPdfService();
        services.AddRabbitMQ();
        services.AddPrintForms();
        services.AddProcessEngines();
        services.AddMaintenance();

        services.AddEventStore();
        services.AddMetrics(Configuration, opt => opt.AddDogStatsd());
        services.AddScoped<IEventPublisher, EventPublisher>();
    }

    public override void Configure(AspNetApplication app)
    {
        try
        {
            FlurlExtensions.ConfigureFlurl();

            app.UseSwagger("Expertus");
            app.UseGraphQLPlayground();
        }
        catch (Exception e)
        {
            // Writing error on Startup and skipping errors so that Creatio runs fine.
            LogManager.GetLogger("Startup").Error(e, "Startup critical error", e);
        }
    }
}
