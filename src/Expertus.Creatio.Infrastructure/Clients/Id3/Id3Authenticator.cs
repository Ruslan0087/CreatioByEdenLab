using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Clients.Id3;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Integrations.Id3;
using Flurl.Http;
using System.Security.Authentication;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Id3;

public class Id3Authenticator : IId3Authenticator
{
    private readonly ISysSettingsService _sysSettingsService;

    public Id3Authenticator(ISysSettingsService sysSettingsService)
    {
        _sysSettingsService = sysSettingsService;
    }

    public async Task<string> AuthenticateAsync(CancellationToken cancellationToken)
    {
        var email = _sysSettingsService.GetValue<string>(SysSettingsConst.BtcAuthorizationID3Email);
        var password = _sysSettingsService.GetValue<string>(SysSettingsConst.BtcAuthorizationID3Password);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        var response = await (serviceUrl + "/api/login")
            .AllowHttpStatus("403")
            .PostJsonAsync(
                new
                {
                    email,
                    password
                },
                cancellationToken: cancellationToken);

        var typedResponse = await response.GetJsonAsync<Id3AuthenticationResponse>();
        if (typedResponse.Status == 1)
        {
            throw new AuthenticationException("Unable to authenticate to Id3");
        }

        return typedResponse.Token;
    }
}
