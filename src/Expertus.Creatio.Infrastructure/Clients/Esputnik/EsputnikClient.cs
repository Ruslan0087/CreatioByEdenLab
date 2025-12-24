using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Integrations.Esputnik.Clients;
using Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;
using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using Flurl.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Esputnik;

public class EsputnikClient : IEsputnikClient
{
    private readonly IEsputnikAuthenticator _esputnikAuthenticator;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILogger<EsputnikClient> _logger;

    public EsputnikClient(
        IEsputnikAuthenticator esputnikAuthenticator,
        ISysSettingsService sysSettingsService,
        ILogger<EsputnikClient> logger)
    {
        _esputnikAuthenticator = esputnikAuthenticator;
        _sysSettingsService = sysSettingsService;
        _logger = logger;
    }

    public async Task AddUpdateClientAsync(
        Guid accountId, EsputnikAddUpdateClientRequest request, CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            await (esputnikUrl + "/api/v1/contact")
                .WithBasicAuth(authData.Login, authData.Password)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
        }
    }

    public async Task AddUpdateClientsBulkAsync(
        Guid accountId, EsputnikAddUpdateClientsBulkRequest request, CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            await (esputnikUrl + "/api/v1/contacts")
                .WithBasicAuth(authData.Login, authData.Password)
                .PostJsonAsync(request, cancellationToken);
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
        }
    }

    public async Task<EsputnikSendPreparedEmailsResponse> SendPreparedMessageAsync(
        Guid accountId,
        string messageId,
        EsputnikSendPreparedEmailsRequest request,
        CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            var response = await (esputnikUrl + $"/api/v1/message/{messageId}/smartsend")
                .WithBasicAuth(authData.Login, authData.Password)
                .PostJsonAsync(request, cancellationToken);

            if (request.Recipients.Count() == 1)
            {
                var singleResponse = await response.GetJsonAsync<EsputnikSendPreparedEmailsSingleResponse>();
                return new EsputnikSendPreparedEmailsResponse
                {
                    Results = new[]
                    {
                        singleResponse.Result
                    }
                };
            }

            return await response.GetJsonAsync<EsputnikSendPreparedEmailsResponse>();
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
            throw;
        }
    }

    public async Task<EsputnikEmailTemplateResponse> GetEmailTemplateAsync(
        Guid accountId,
        string campaignTemplateId,
        CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            var response = await (esputnikUrl + $"/api/v1/messages/email/{campaignTemplateId}")
                .WithBasicAuth(authData.Login, authData.Password)
                .AllowHttpStatus(HttpStatusCode.NotFound)
                .GetAsync(cancellationToken);
            return response.StatusCode == (int)HttpStatusCode.OK ?
                await response.GetJsonAsync<EsputnikEmailTemplateResponse>() :
                new EsputnikEmailTemplateResponse();
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
            throw;
        }
    }

    public async Task RemoveEmailUnsubscribeAsync(Guid accountId, string email, CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            await (esputnikUrl + "/api/v1/emails/unsubscribed/delete")
                .WithBasicAuth(authData.Login, authData.Password)
                .AllowHttpStatus(HttpStatusCode.NotFound)
                .PostJsonAsync(
                    new
                    {
                        emails = new List<string> { email }
                    },
                    cancellationToken);
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
            throw;
        }
    }

    public async Task<ICollection<EsputnikGetContactActivity>> GetContactActivitiesAsync(
        Guid accountId,
        EsputnikGetContactActivitiesRequest request,
        CancellationToken cancellationToken)
    {
        var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, cancellationToken);
        var esputnikUrl = GetApiUrl();

        try
        {
            var response = await (esputnikUrl + "/api/v2/contacts/activity")
                .WithBasicAuth(authData.Login, authData.Password)
                .SetQueryParams(request.ToQueryParams())
                .GetJsonAsync<ICollection<EsputnikGetContactActivity>>(cancellationToken);
            return response;
        }
        catch (FlurlHttpException ex)
        {
            var response = await ex.GetResponseStringAsync();
            _logger.LogError(ex, "Esputnik error received with {@StatusCode}. Response {@Response}", ex.StatusCode, response);
            return Array.Empty<EsputnikGetContactActivity>();
        }
    }

    private string GetApiUrl()
    {
        var esputnikUrl = _sysSettingsService.GetValue<string>(SysSettingsConst.EsputnikApiUrl);
        if (string.IsNullOrEmpty(esputnikUrl))
        {
            throw new BusinessException("Esputnik url is empty");
        }

        return esputnikUrl;
    }
}
