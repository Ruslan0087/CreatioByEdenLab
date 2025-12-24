using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.Leads.Commands;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class CreateCampaignNewLeadActivityConsumer : IConsumer<CreateCampaignNewLeadActivity>
{
    private readonly IMediator _mediator;

    public CreateCampaignNewLeadActivityConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<CreateCampaignNewLeadActivity> context)
    {
        await _mediator.Send(new CreateCampaignNewLeadActivityCommand(context.Message.LeadId));
    }
}
