using Expertus.Creatio.Contracts.Messages.Contracts;
using Expertus.Creatio.Core.Features.Contracts.Commands;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class MergeContractsFromOrderConsumer : IConsumer<MergeContractsFromOrderMessage>
{
    private readonly IMediator _mediator;

    public MergeContractsFromOrderConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<MergeContractsFromOrderMessage> context)
    {
        await _mediator.Send(new MergeContractsFromOrderCommand(context.Message.OrderId));
        await _mediator.Send(new CancelOrderContractsCommand(context.Message.OrderId));
    }
}
