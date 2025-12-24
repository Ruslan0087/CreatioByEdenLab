using AutoMapper;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Integrations.Esputnik;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;

namespace Expertus.Creatio.Api.Consumers;

public class SaveEsputnikContactEmailActivityConsumer : IConsumer<SaveEsputnikContactEmailActivity>
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ILogger<SaveEsputnikContactEmailActivityConsumer> _logger;
    private readonly ISysSettingsService _sysSettingsService;

    public SaveEsputnikContactEmailActivityConsumer(
        IMediator mediator,
        IMapper mapper,
        ILogger<SaveEsputnikContactEmailActivityConsumer> logger,
        ISysSettingsService sysSettingsService)
    {
        _mediator = mediator;
        _mapper = mapper;
        _logger = logger;
        _sysSettingsService = sysSettingsService;
    }

    public async Task Consume(ConsumeContext<SaveEsputnikContactEmailActivity> context)
    {
        var logEnabled = _sysSettingsService.GetValue<bool>(SysSettingsConst.EsputnikWebhooksLogging);
        if (logEnabled)
        {
            _logger.LogInformation("Save esputnik contact email activity request consumed with {@MessageId}", context.MessageId);
        }

        try
        {
            var emailActivities = context.Message.Activities
                .Where(x => x.MediaType == EsputnikConstants.MediaTypes.Email).ToList();
            if (emailActivities.Count > 0)
            {
                await _mediator.Send(_mapper.Map<UpdateEmailCampaignAudienceCommand>(emailActivities));
            }

            var unsubscribedActivities =
                emailActivities.Where(x => x.Status == EsputnikConstants.ActivityStatuses.Unsubscribed);
            if (unsubscribedActivities.Any())
            {
                await _mediator.Send(_mapper.Map<UnsubscribeContactDirectionCommand>(unsubscribedActivities));
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Save esputnik contact email activity request failed with {@MessageId}", context.MessageId);
        }

        if (logEnabled)
        {
            _logger.LogInformation("Save esputnik contact email activity request completed with {@MessageId}", context.MessageId);
        }
    }
}
