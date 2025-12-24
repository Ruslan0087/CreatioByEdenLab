using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Events.EmailCampaigns;
using Expertus.Creatio.Data;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events;

public class EmailCampaignCreatedConsumer : IConsumer<EmailCampaignCreated>
{
    private readonly IEsputnikService _esputnikService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IEmailCampaignsService _emailCampaignsService;

    public EmailCampaignCreatedConsumer(
        IEsputnikService esputnikService,
        IDateTimeService dateTimeService,
        IEmailCampaignsService emailCampaignsService)
    {
        _esputnikService = esputnikService;
        _dateTimeService = dateTimeService;
        _emailCampaignsService = emailCampaignsService;
    }

    public async Task Consume(ConsumeContext<EmailCampaignCreated> context)
    {
        if (context.Message.StatusId == DbConst.EmailCampaigns.Statuses.Scheduled &&
            context.Message.StartDate >= _dateTimeService.UtcNow)
        {
            _emailCampaignsService.ScheduleCampaign(
                context.Message.Id,
                context.Message.Name,
                context.Message.StartDate);
        }

        if (context.Message.EsputnikAccountId is null)
        {
            return;
        }

        await _esputnikService.UpdateEmailCampaignNameAsync(
            context.Message.Id,
            context.CancellationToken);
    }
}
