using Edenlab.Creatio.Process.Extensions;
using Edenlab.Creatio.Web.Abstractions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Terrasoft.Core;

namespace Expertus.Creatio.Process
{
    public class ProcessesServiceConfigurator : IServiceConfigurator
    {
        public int Order => 1;
        public AppConnection AppConnection { get; }

        public ProcessesServiceConfigurator(AppConnection appConnection)
        {
            AppConnection = appConnection;
        }

        public void ConfigureServices(IServiceCollection serviceCollection, IConfiguration configuration)
        {
            serviceCollection.AddUserTaskMediator(typeof(ProcessesServiceConfigurator));
        }
    }
}
