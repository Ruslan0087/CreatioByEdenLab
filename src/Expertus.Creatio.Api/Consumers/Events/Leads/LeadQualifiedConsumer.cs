using Expertus.Creatio.Contracts.Messages.Events.Leads;
using Expertus.Creatio.Core.Features.Leads.Commands;
using Expertus.Creatio.Data;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events.Leads;

public class LeadQualifiedConsumer : IConsumer<LeadQualified>
{
    private readonly IMediator _mediator;

    public LeadQualifiedConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<LeadQualified> context)
    {
        if (context.Message.LeadTypeId == DbConst.Leads.Types.NewSales)
        {
            await _mediator.Send(new SetCampaignNewSalesLeadCommand(context.Message.Id), context.CancellationToken);
        }
    }
}
