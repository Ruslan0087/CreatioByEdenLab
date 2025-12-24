using Flurl.Http;
using Flurl.Serialization.TextJson;

namespace Expertus.Creatio.Api.Extensions;

public static class FlurlExtensions
{
    public static void ConfigureFlurl()
    {
        FlurlHttp.Configure(settings =>
        {
            settings.JsonSerializer = new TextJsonSerializer();
        });
    }
}
