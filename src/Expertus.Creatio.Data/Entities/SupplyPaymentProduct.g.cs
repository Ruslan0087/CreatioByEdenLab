#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SupplyPaymentProduct : BaseEntity
{
    public Guid ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal Amount { get; set; }
    public Guid? SupplyPaymentElementId { get; set; }
    public decimal BaseQuantity { get; set; }
    public OrderProduct? Product { get; set; }
    public SupplyPaymentElement? SupplyPaymentElement { get; set; }
}
#nullable disable
