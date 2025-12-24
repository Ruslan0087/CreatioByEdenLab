using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Contracts.Messages.Events.Activities;
using Expertus.Creatio.Contracts.Messages.Events.Contacts;
using Expertus.Creatio.Contracts.Messages.Events.EmailCampaigns;
using Expertus.Creatio.Contracts.Messages.Events.Jobs;
using Expertus.Creatio.Contracts.Messages.Events.Leads;
using Expertus.Creatio.Contracts.Messages.Events.Orders;
using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure;

public class EventPublisher : IEventPublisher
{
    private readonly ICreatioBus _creatioBus;

    public EventPublisher(ICreatioBus creatioBus)
    {
        _creatioBus = creatioBus;
    }

    public async Task LeadQualified(Lead lead, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(
            new LeadQualified
            {
                Id = lead.Id,
                LeadTypeId = lead.LeadTypeId
            },
            cancellationToken);
    }

    public async Task LeadId3BatchStored(Guid batchId, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(new LeadId3BatchStored(batchId), cancellationToken);
    }

    public async Task JobCreated(Job job, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(
            new JobCreated
            {
                Id = job.Id,
                Name = job.Name,
                MacroJobId = job.BtcMacroJobId,
                Id3Code = job.BtcJobId3,
                RecordInactive = job.RecordInactive
            },
            cancellationToken);
    }

    public async Task JobUpdated(Job job, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(
            new JobUpdated
            {
                Id = job.Id,
                Name = job.Name,
                MacroJobId = job.BtcMacroJobId,
                Id3Code = job.BtcJobId3,
                RecordInactive = job.RecordInactive
            },
            cancellationToken);
    }

    public async Task ContactCreated(Contact contact, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(new ContactCreated { Id = contact.Id }, cancellationToken);
    }

    public async Task EmailCampaignCreated(EdlEmailCampaign emailCampaign, CancellationToken cancellationToken = default)
    {
        var @event = new EmailCampaignCreated
        {
            Id = emailCampaign.Id,
            Name = emailCampaign.Name,
            StatusId = emailCampaign.StatusId!.Value,
            StartDate = emailCampaign.StartDate,
            EsputnikAccountId = emailCampaign.EsputnikAccountId
        };
        await _creatioBus.Publish(@event, cancellationToken);
    }

    public async Task EmailCampaignUpdated(
        EdlEmailCampaign emailCampaign,
        List<string> changedProperties,
        CancellationToken cancellationToken = default)
    {
        var @event = new EmailCampaignUpdated
        {
            Id = emailCampaign.Id,
            Name = emailCampaign.Name,
            StatusId = emailCampaign.StatusId!.Value,
            StartDate = emailCampaign.StartDate,
            EsputnikAccountId = emailCampaign.EsputnikAccountId,
            ChangedProperties = changedProperties
        };
        await _creatioBus.Publish(@event, cancellationToken);
    }

    public async Task ReceiptOrderUpdated(BtcReceipt receipt, Guid? oldOrderId, CancellationToken cancellationToken = default)
    {
        var @event = new ReceiptOrderUpdated
        {
            ReceiptId = receipt.Id,
            OldOrderId = oldOrderId,
            NewOrderId = receipt.BtcOrderId
        };
        await _creatioBus.Publish(@event, cancellationToken);
    }

    public async Task ActivityCreated(Activity activity, CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(new ActivityCreated { Id = activity.Id }, cancellationToken);
    }
}
