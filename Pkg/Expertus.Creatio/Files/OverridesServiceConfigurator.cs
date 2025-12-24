using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Web.Abstractions;
using Expertus.Creatio.Abstractions.Compability;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Compability;
using Expertus.Creatio.Core;
using Expertus.Creatio.Macros;
using Expertus.Creatio.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using System;
using Terrasoft.Common;
using Terrasoft.Configuration;
using Terrasoft.Core;
using Terrasoft.Core.Entities.Events;
using Terrasoft.Core.Factories;
using Terrasoft.Messaging.Common;
using IAsyncReportGenerator = Expertus.Creatio.Abstractions.Features.PrintForms.IAsyncReportGenerator;

namespace Expertus.Creatio
{
    public class OverridesServiceConfigurator : IServiceConfigurator
    {
        public int Order => 0;
        public AppConnection AppConnection { get; }

        public OverridesServiceConfigurator(AppConnection appConnection)
        {
            AppConnection = appConnection;
        }

        public void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            AddWebSockets(serviceCollection);
            AddServices(serviceCollection);
            AddMacros(serviceCollection, typeof(ICoreAssemblyMarker), typeof(IExpressionConverter));
            ClassFactory.ReBind<BaseEntityEventListener, EdlActivityParticipantRightsEventListener>(
                typeof(ActivityParticipantRightsEventListener).AssemblyQualifiedName);
            serviceCollection.AddSingleton<IDeduplicationActionHelperFactory, EdlDeduplicationActionHelperFactory>();
            serviceCollection.AddScoped<IActivityHelper, EdlActivityHelper>();
        }

        private void AddWebSockets(IServiceCollection services)
        {
            services.AddSingleton<IMsgChannelManager>(x => MsgChannelManager.Instance);
            services.AddScoped<ILiveUpdatesService, LiveUpdatesService>();
        }

        private void AddMacros(IServiceCollection services, params Type[] markerTypes)
        {
            services.Configure<MacrosConfig>(x =>
                x.MacrosAssemblyMarkers.AddRange(markerTypes));
            services.TryAddSingleton(serviceProvider =>
                serviceProvider.GetRequiredService<IOptions<MacrosConfig>>().Value);
            services.Scan(scan => scan.FromAssembliesOf(markerTypes)
                .AddClasses(c => c.AssignableTo<IMacros>())
                .AddClasses(c => c.AssignableTo<IExpressionConverter>())
                .AsSelf().WithScopedLifetime());
            ClassFactory.ReBind<IReportGenerator, EdlWordReportGenerator>("Word");
            services.AddScoped<IReportGenerator, EdlWordReportGenerator>();
            services.AddScoped<IAsyncReportGenerator, EdlWordReportGenerator>();
        }

        private void AddServices(IServiceCollection services)
        {
            services.AddScoped<IPrintFormsService, PrintFormsService>();
        }
    }
}
