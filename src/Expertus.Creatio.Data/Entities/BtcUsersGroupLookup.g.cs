#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcUsersGroupLookup : BaseLookup
{
    public Guid? BtcSalesGroupHeadId { get; set; }
    public Guid? BtcSalesUnitId { get; set; }
    public Guid? BtcSalesDirectionId { get; set; }
    public Guid? BtcSalesDirectionHeadId { get; set; }
    public Contact? BtcSalesGroupHead { get; set; }
    public BtcSalesUnitLookup? BtcSalesUnit { get; set; }
    public BtcSalesDirectionsLookup? BtcSalesDirection { get; set; }
    public Contact? BtcSalesDirectionHead { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
