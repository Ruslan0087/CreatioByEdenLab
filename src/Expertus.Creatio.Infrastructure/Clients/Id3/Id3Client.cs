using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Clients.Id3;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Integrations.Id3.Accounts;
using Expertus.Creatio.Data.Integrations.Id3.Autologin;
using Expertus.Creatio.Data.Integrations.Id3.Jobs;
using Expertus.Creatio.Data.Integrations.Id3.Licenses;
using Expertus.Creatio.Data.Integrations.Id3.Profiles;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using Expertus.Creatio.Infrastructure.Extensions;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Id3;

public class Id3Client : IId3Client
{
    private readonly IId3Authenticator _id3Authenticator;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILogger<Id3Client> _logger;

    public Id3Client(
        IId3Authenticator id3Authenticator,
        ISysSettingsService sysSettingsService,
        ILogger<Id3Client> logger)
    {
        _id3Authenticator = id3Authenticator;
        _sysSettingsService = sysSettingsService;
        _logger = logger;
    }

    public async Task<Id3ChangeUserEmailResponse> ChangeUserEmailAsync(Id3ChangeUserEmailRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            var response = await (serviceUrl + "/api/change_email")
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);

            return await response.GetJsonAsync<Id3ChangeUserEmailResponse>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 Change user email faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task<Id3PutProfileResponse> PutProfileAsync(Id3PutProfileRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            var response = await (serviceUrl + "/api/add_profile")
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);

            return await response.GetJsonAsync<Id3PutProfileResponse>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 put profile faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task<Id3UpdateProfileResponse> UpdateProfileAsync(Id3UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            var response = await (serviceUrl + "/api/update_profile")
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);

            return await response.GetJsonAsync<Id3UpdateProfileResponse>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 update profile faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task<Id3AutoLoginSendIdResponse> GetSendIdAsync(CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            var response = await (serviceUrl + "/api/sendId")
                .WithId3Token(token)
                .PostJsonAsync(new { }, cancellationToken);

            return await response.GetJsonAsync<Id3AutoLoginSendIdResponse>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 api/sendId faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task<Id3UpdateUserDirectionResponse?> UpdateProfileDirectionsAsync(string userId, ICollection<Id3UpdateUserDirectionRequest> request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        _logger.LogInformation("Sending Id3 api/set_newsletters/{@UserId} {@Request}", userId, request);
        try
        {
            var response = await $"{serviceUrl}/api/set_newsletters/{userId}"
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken)
                .ReceiveJson<Id3UpdateUserDirectionResponse>();
            _logger.LogInformation("Id3 api/set_newsletters/{@UserId} respond with {@Response}", userId, response);
            return response;
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 api/set_newsletters faulted with {@Request} {@Response}", request, errorResponse);
            throw;
        }
    }

    public async Task UpdateJobAsync(Id3UpdateJobRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            await $"{serviceUrl}/api/jobsDirectionSingle"
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 update job faulted with {@Request} {@Response}", request, errorResponse);
            throw;
        }
    }

    public async Task UpdateUserCareerAsync(string userId, Id3UpdateUserCareerRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            await $"{serviceUrl}/api/jobExperience/{userId}"
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 update job faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task ChangeUserLicenseAsync(Id3ChangeUserLicenseRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            await $"{serviceUrl}/api/change_user_ukd"
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 api/change_user_ukd faulted with {@Request} {@Response}", request, errorResponse);
            throw;
        }
    }

    public async Task<Id3Response> UpdateLicenseAsync(Id3UpdateLicenseRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        _logger.LogInformation("Sending Id3 api/update_ukd {@Request}", request);
        try
        {
            var response = await (serviceUrl + "/api/update_ukd")
                .WithId3Token(token)
                .AllowHttpStatus(HttpStatusCode.BadRequest)
                .PostJsonAsync(request, cancellationToken);

            return await response.GetJsonAsync<Id3Response>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 api/update_ukd faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task<Id3LicenseLinkResponse> GetLicenseLinkAsync(Id3LicenseLinkRequest request, CancellationToken cancellationToken = default)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        _logger.LogInformation("Sending Id3 /api/get_alogin {@Request}", request);
        try
        {
            var response = await (serviceUrl + "/api/get_alogin")
                .WithId3Token(token)
                .AllowHttpStatus(HttpStatusCode.BadRequest)
                .PostJsonAsync(request, cancellationToken);
            return await response.GetJsonAsync<Id3LicenseLinkResponse>();
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 /api/get_alogin faulted with {@Response}", errorResponse);
            throw;
        }
    }

    public async Task UpdateAccountAsync(string edpou, Id3UpdateAccountRequest request, CancellationToken cancellationToken)
    {
        var token = await _id3Authenticator.AuthenticateAsync(cancellationToken);
        var serviceUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3ApiUrl);

        try
        {
            await $"{serviceUrl}/api/account/{edpou}"
                .WithId3Token(token)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException fe)
        {
            var errorResponse = await fe.GetResponseStringAsync();
            _logger.LogError(fe, "Id3 update account faulted with {@Response}", errorResponse);
        }
    }
}
