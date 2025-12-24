using Expertus.Creatio.Data.Integrations.Esputnik.Clients;
using Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;
using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Clients.Esputnik;

public interface IEsputnikClient
{
    Task AddUpdateClientAsync(
        Guid accountId,
        EsputnikAddUpdateClientRequest request,
        CancellationToken cancellationToken);

    Task AddUpdateClientsBulkAsync(
        Guid accountId,
        EsputnikAddUpdateClientsBulkRequest request,
        CancellationToken cancellationToken);

    Task<EsputnikSendPreparedEmailsResponse> SendPreparedMessageAsync(
        Guid accountId,
        string messageId,
        EsputnikSendPreparedEmailsRequest request,
        CancellationToken cancellationToken);

    Task<EsputnikEmailTemplateResponse> GetEmailTemplateAsync(
        Guid accountId,
        string campaignTemplateId,
        CancellationToken cancellationToken);

    Task RemoveEmailUnsubscribeAsync(
        Guid accountId,
        string email,
        CancellationToken cancellationToken);

    Task<ICollection<EsputnikGetContactActivity>> GetContactActivitiesAsync(
        Guid accountId,
        EsputnikGetContactActivitiesRequest request,
        CancellationToken cancellationToken);
}
