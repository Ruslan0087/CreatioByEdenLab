using Flurl.Http;

namespace Expertus.Creatio.Infrastructure.Extensions;

internal static class FlurlExtensions
{
    public static IFlurlRequest WithId3Token(this string url, string token)
    {
        return url.WithHeader("x-dodtk-tka", token);
    }

    public static IFlurlRequest WithId3Token(this IFlurlRequest request, string token)
    {
        return request.WithHeader("x-dodtk-tka", token);
    }

    public static IFlurlRequest WithPdfServiceApiKey(this string url, string apiKey)
    {
        return url.WithHeader("X-Api-Key", apiKey);
    }
}
