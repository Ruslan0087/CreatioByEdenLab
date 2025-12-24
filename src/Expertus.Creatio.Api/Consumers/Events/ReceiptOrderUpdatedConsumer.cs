using Expertus.Creatio.Contracts.Messages.Events.Orders;
using Expertus.Creatio.Core.Features.Orders.Commands;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events;

public class ReceiptOrderUpdatedConsumer : IConsumer<ReceiptOrderUpdated>
{
    private readonly IMediator _mediator;

    public ReceiptOrderUpdatedConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<ReceiptOrderUpdated> context)
    {
        if (context.Message.OldOrderId is null)
        {
            return;
        }

        await _mediator.Send(
            new RecalculateOrderPaymentDataCommand(context.Message.OldOrderId.Value, context.Message.ReceiptId),
            context.CancellationToken);
    }
}
