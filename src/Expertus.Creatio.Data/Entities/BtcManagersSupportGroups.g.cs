#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcManagersSupportGroups : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid? BtcBtcSupportGroupsContactId { get; set; }
    public Guid? BtcContactId { get; set; }
    public BtcSupportGroupsContact? BtcBtcSupportGroupsContact { get; set; }
    public Contact? BtcContact { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
