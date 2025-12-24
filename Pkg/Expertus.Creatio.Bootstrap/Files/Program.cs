using Edenlab.Creatio.Web.Abstractions;
using Edenlab.Creatio.Web.AspNet.Extensions;
using Edenlab.Creatio.Web.Hosting;
using NLog;
using Terrasoft.Core;

namespace Expertus.Creatio.Bootstrap.Files;

public static class Program
{
    private static IWebHost? _host;
    
    public static void Main(AppConnection appConnection)
    {
        _host = WebHost.Create(appConnection).Build();
        _host.RunNetFramework();

        LogManager.GetLogger("Startup").Info("Application started");
    }

    public static void Shutdown()
    {
        _host?.Shutdown();

        LogManager.GetLogger("Startup").Info("Application shutdown");
    }
}

