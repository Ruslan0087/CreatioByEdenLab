namespace Expertus.Creatio.Contracts.Messages.Events.Orders;

public class ReceiptOrderUpdated
{
    public Guid ReceiptId { get; set; }
    public Guid? OldOrderId { get; set; }
    public Guid? NewOrderId { get; set; }
}
