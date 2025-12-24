using Edenlab.Creatio.Diagnostics.Logging.Extensions;
using Edenlab.Creatio.Web.Extensions;
using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Abstractions.Clients.Id3;
using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Abstractions.Features.PrintForms;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Validation;
using Expertus.Creatio.Api;
using Expertus.Creatio.Core;
using Expertus.Creatio.Core.Factories;
using Expertus.Creatio.Core.Services;
using Expertus.Creatio.Core.Validation;
using Expertus.Creatio.Infrastructure.Clients.Esputnik;
using Expertus.Creatio.Infrastructure.Clients.Id3;
using Expertus.Creatio.Infrastructure.Clients.PdfService;
using Expertus.Creatio.Infrastructure.RabbitMQ;
using Expertus.Creatio.Infrastructure.Repositories;
using FluentValidation;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Terrasoft.Core;
using Terrasoft.Core.Configuration;

namespace Expertus.Creatio.Bootstrap.Files;

public static class ServiceCollectionExtensions
{
    public static void AddEsputnik(this IServiceCollection services)
    {
        services.AddScoped<IEsputnikAuthenticator, EsputnikAuthenticator>();
        services.Decorate<IEsputnikAuthenticator, EsputnikCachedAuthenticator>();
        services.AddScoped<IEsputnikClient, EsputnikClient>();
        services.AddScoped<IEsputnikService, EsputnikService>();
    }

    public static void AddId3(this IServiceCollection services)
    {
        services.AddScoped<IId3Authenticator, Id3Authenticator>();
        services.Decorate<IId3Authenticator, Id3CachedAuthenticator>();
        services.AddScoped<IId3Client, Id3Client>();
        services.AddScoped<IId3Service, Id3Service>();
    }

    public static void AddPdfService(this IServiceCollection services)
    {
        services.AddScoped<IPdfServiceClient, PdfServiceClient>();
    }

    public static void AddRabbitMQ(this IServiceCollection services)
    {
        services.AddScoped<IRabbitMQService, RabbitMQService>();
    }

    public static void AddMaintenance(this IServiceCollection services)
    {
        services.AddScoped<IMaintenanceService, MaintenanceService>();
        services.AddScoped<ISessionService, SessionService>();
    }

    public static void AddPrintForms(this IServiceCollection services)
    {
        services.AddScoped<IPrintFormMacrosApplierFactory, PrintFormMacrosApplierFactory>();
        services.Scan(x => x.FromAssemblyOf<ICoreAssemblyMarker>()
            .AddClasses(y => y.AssignableTo<IPrintFormMacrosApplier>())
            .AsSelfWithInterfaces()
            .WithScopedLifetime());
    }

    public static void AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<IOrdersService, OrdersService>();
        services.AddScoped<IEmailCampaignsService, EmailCampaignsService>();
        services.AddScoped<ILeadsService, LeadsService>();
        services.AddScoped<IWordService, WordService>();
        services.AddScoped<IDocumentsService, DocumentsService>();
        services.AddScoped<IUniqueCodeService, UniqueCodeService>();
        services.AddScoped<ILotsService, LotsService>();
        services.AddScoped<IContactsService, ContactsService>();
    }

    public static void AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IEmailCampaignAudienceRepository, EmailCampaignAudienceRepository>();
        services.AddScoped<IJobsRepository, JobsRepository>();
        services.AddScoped<ICampaignEventsLookupRepository, CachedCampaignEventsLookupRepository>();
        services.AddScoped<IProductsRepository, ProductsRepository>();
        services.AddScoped<ILotsRepository, LotsRepository>();
        services.AddScoped<IErrorQueue1CRepository, ErrorQueue1CRepository>();
        services.AddScoped<ILogBaseRepository, LogBaseRepository>();
        services.AddScoped<ISTLogRepository, STLogRepository>();
        services.AddScoped<ICampaignEventsDetailRepository, CachedCampaignEventsDetailRepository>();
        services.AddScoped<ICampaignProductsRepository, CachedCampaignProductsRepository>();
        services.AddScoped<IActivitiesRepository, ActivitiesRepository>();
        services.AddScoped<ILeadsRepository, LeadsRepository>();
        services.AddScoped<IPrintFormSettingsRepository, PrintFormSettingsRepository>();
        services.AddScoped<ICampaignsRepository, CampaignsRepository>();
        services.AddScoped<IContactsRepository, ContactsRepository>();
    }

    public static void AddValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<ICoreAssemblyMarker>();
        services.AddValidatorsFromAssemblyContaining<IApiAssemblyMarker>();
        services.AddScoped<IAccountValidator, AccountValidator>();
        services.AddScoped<IAccountCommunicationValidator, AccountCommunicationValidator>();
    }

    public static void AddExpertusLogging(this IServiceCollection services, IConfiguration configuration, AppConnection appConnection)
    {
        services.AddLogging(logging =>
        {
            logging.AddCreatioNLog(configuration, nlog =>
            {
                nlog
                    .ExcludeLog("AccessTokenLogging")
                    .ExcludeLog("Authentication")
                    .ExcludeLog("Build")
                    .ExcludeLog("Calendar")
                    .ExcludeLog("Client.Client")
                    .ExcludeLog("ContactEnrichment")
                    .ExcludeLog("Creatio.Metrics.Exporter.MetricsExporter")
                    .ExcludeLog("Creatio.Metrics.Exporter.Prometheus.PrometheusSender")
                    .ExcludeLog("Deduplication")
                    .ExcludeLog("EmailListener")
                    .ExcludeLog("EmailMining")
                    .ExcludeLog("Exchange")
                    .ExcludeLog("ExchangeListener")
                    .ExcludeLog("Imap")
                    .ExcludeLog("IncidentRegistration")
                    .ExcludeLog("MacrosHelperV2")
                    .ExcludeLog("ML")
                    .ExcludeLog("Terrasoft.Configuration.QueuesUtilities")
                    .ExcludeLog("Terrasoft.Core.FeatureToggling.DbFeatureProvider")
                    .ExcludeLog("Terrasoft.Core.Scheduler.RunAppJob")
                    .ExcludeLog("ThreadPool")
                    .ExcludeLog("TouchPoints")
                    .ExcludeLog("WebSocket")
                    .ExcludeLog("System.Net.Http.HttpClient.Default.ClientHandler")
                    .ExcludeLog("System.Net.Http.HttpClient.Default.LogicalHandler")
                    .AddDatadogHttpTarget(
                        SysSettings.GetValue(appConnection.SystemUserConnection, "DatadogApiKey", string.Empty),
                        SysSettings.GetValue(appConnection.SystemUserConnection, "DatadogEndpoint", string.Empty),
                        SysSettings.GetValue(appConnection.SystemUserConnection, "DatadogService", string.Empty) ?? "creatio-expertus")
                    .LogConfigurator.AddDatadogFileTarget();
            });
        });
    }

    public static void AddExpertusMassTransit(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMessageBus(configuration, bus =>
        {
            bus.AddConsumers(typeof(IApiAssemblyMarker).Assembly);
        });
    }
}
