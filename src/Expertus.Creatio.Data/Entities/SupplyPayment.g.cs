#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SupplyPayment : BaseEntity
{
    public int Position { get; set; }
    public Guid? TypeId { get; set; }
    public Guid? DelayTypeId { get; set; }
    public int Delay { get; set; }
    public decimal Percentage { get; set; }
    public SupplyPaymentType? Type { get; set; }
    public SupplyPaymentDelay? DelayType { get; set; }
}
#nullable disable
