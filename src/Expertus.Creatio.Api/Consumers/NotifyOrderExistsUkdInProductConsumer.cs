using Expertus.Creatio.Contracts.Messages.Orders;
using Expertus.Creatio.Core.Features.Orders.Commands;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class NotifyOrderExistsUkdInProductConsumer : IConsumer<NotifyOrderExistsUkdInProductMessage>
{
    private readonly IMediator _mediator;

    public NotifyOrderExistsUkdInProductConsumer(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<NotifyOrderExistsUkdInProductMessage> context)
    {
        var command = new NotifyOrderExistsUkdInProductCommand(
            context.Message.OrderId,
            context.Message.ContactId);
        await _mediator.Send(command, context.CancellationToken);
    }
}
