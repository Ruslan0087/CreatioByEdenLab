#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record InvoiceProduct : BaseProductEntry
{
    public Guid InvoiceId { get; set; }
    public Guid? SupplyPaymentProductId { get; set; }
    public Invoice? Invoice { get; set; }
    public SupplyPaymentProduct? SupplyPaymentProduct { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
