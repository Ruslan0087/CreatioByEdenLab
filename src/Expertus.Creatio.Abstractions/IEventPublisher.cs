using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions;

public interface IEventPublisher
{
    Task LeadQualified(Lead lead, CancellationToken cancellationToken = default);
    Task LeadId3BatchStored(Guid batchId, CancellationToken cancellationToken = default);

    Task JobCreated(Job job, CancellationToken cancellationToken = default);
    Task JobUpdated(Job job, CancellationToken cancellationToken = default);

    Task ContactCreated(Contact contact, CancellationToken cancellationToken = default);

    Task EmailCampaignCreated(EdlEmailCampaign emailCampaign, CancellationToken cancellationToken = default);
    Task EmailCampaignUpdated(EdlEmailCampaign emailCampaign, List<string> changedProperties, CancellationToken cancellationToken = default);

    Task ReceiptOrderUpdated(BtcReceipt receipt, Guid? oldOrderId, CancellationToken cancellationToken = default);

    Task ActivityCreated(Activity activity, CancellationToken cancellationToken = default);
}
