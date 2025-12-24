using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Extensions;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Events.EmailCampaigns;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MassTransit;
using System.Linq;

namespace Expertus.Creatio.Api.Consumers.Events;

public class EmailCampaignUpdatedConsumer : IConsumer<EmailCampaignUpdated>
{
    private readonly IEsputnikService _esputnikService;
    private readonly IEmailCampaignsService _emailCampaignsService;
    private readonly IDateTimeService _dateTimeService;

    public EmailCampaignUpdatedConsumer(
        IEsputnikService esputnikService,
        IEmailCampaignsService emailCampaignsService,
        IDateTimeService dateTimeService)
    {
        _esputnikService = esputnikService;
        _emailCampaignsService = emailCampaignsService;
        _dateTimeService = dateTimeService;
    }

    public async Task Consume(ConsumeContext<EmailCampaignUpdated> context)
    {
        var campaign = context.Message;
        var changedProperties = context.Message.ChangedProperties;

        if ((changedProperties.Any(x => x == nameof(EdlEmailCampaign.StatusId)) &&
                (campaign.StatusId == DbConst.EmailCampaigns.Statuses.Canceled ||
                    campaign.StatusId == DbConst.EmailCampaigns.Statuses.Draft)) ||
            (campaign.StatusId == DbConst.EmailCampaigns.Statuses.Scheduled &&
                changedProperties.Any(x => x == nameof(EdlEmailCampaign.StartDate))))
        {
            _emailCampaignsService.CancelCampaign(campaign.Id, campaign.Name);
        }

        if (changedProperties.Any(x => x.In(nameof(EdlEmailCampaign.StatusId), nameof(EdlEmailCampaign.StartDate))) &&
            campaign.StatusId == DbConst.EmailCampaigns.Statuses.Scheduled &&
            campaign.StartDate >= _dateTimeService.UtcNow)
        {
            _emailCampaignsService.ScheduleCampaign(campaign.Id, campaign.Name, campaign.StartDate);
        }

        if (context.Message.ChangedProperties.Contains(nameof(EdlEmailCampaign.EsputnikTemplate)) &&
            campaign.EsputnikAccountId is not null)
        {
            await _esputnikService.UpdateEmailCampaignNameAsync(
                campaign.Id,
                context.CancellationToken);
        }
    }
}
