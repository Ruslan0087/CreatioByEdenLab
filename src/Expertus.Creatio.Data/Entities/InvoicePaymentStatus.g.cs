#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record InvoicePaymentStatus : BaseLookup
{
    public bool FinalStatus { get; set; }
    public override string ToString() => Name;
}
#nullable disable
