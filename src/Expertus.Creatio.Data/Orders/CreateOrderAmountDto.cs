namespace Expertus.Creatio.Data.Orders;

public class CreateOrderAmountDto
{
    public decimal SumAmount { get; set; }
    public decimal SumAmountVat { get; set; }
    public decimal SumAmountWithoutVat { get; set; }
}
