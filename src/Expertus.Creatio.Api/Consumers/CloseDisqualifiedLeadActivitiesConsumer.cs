using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.Leads.Commands;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;

namespace Expertus.Creatio.Api.Consumers;

public class CloseDisqualifiedLeadActivitiesConsumer : IConsumer<CloseDisqualifiedLeadActivities>
{
    private readonly IMediator _mediator;
    private readonly ILogger<CloseDisqualifiedLeadActivitiesConsumer> _logger;

    public CloseDisqualifiedLeadActivitiesConsumer(
        IMediator mediator,
        ILogger<CloseDisqualifiedLeadActivitiesConsumer> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CloseDisqualifiedLeadActivities> context)
    {
        try
        {
            await _mediator.Send(new CloseDisqualifiedLeadActivitiesCommand(context.Message.LeadId));
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while closing lead activities after disqualification with {@Request} request",
                context.Message);
        }
    }
}
