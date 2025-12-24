#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcSalesDirectionsLookup : BaseLookup
{
    public Guid? BtcSalesDirectionHeadId { get; set; }
    public Contact? BtcSalesDirectionHead { get; set; }

    public override string ToString() => Name;
}
#nullable disable
