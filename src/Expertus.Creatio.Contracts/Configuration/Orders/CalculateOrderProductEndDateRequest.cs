namespace Expertus.Creatio.Contracts.Configuration.Orders;

public class CalculateOrderProductEndDateRequest
{
    public Guid OrderId { get; init; }
    public DateTime StartDate { get; init; }
    public int Interval { get; init; }
    public Guid? ProductId { get; init; }
    public Guid? LotId { get; init; }
}
