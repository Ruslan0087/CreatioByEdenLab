using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface IEsputnikService
{
    Task AddUpdateContactAsync(Guid contactId, Guid? directionId = default, CancellationToken cancellationToken = default);
    Task<EsputnikTemplatedEmailResult> SendTemplatedEmailsAsync(
        EsputnikTemplatedEmail email, CancellationToken cancellationToken = default);
    Task UpdateEmailCampaignNameAsync(Guid emailCampaignId, CancellationToken cancellationToken = default);
    Task AddUpdateContactsBulkAsync(CancellationToken cancellationToken = default);
    Task RemoveUnsubscribeEmailAsync(Guid contactDirectionId, CancellationToken cancellationToken = default);
    Task ProcessContactActivitiesAsync(DateTime dateFrom = default, CancellationToken cancellationToken = default);
}
