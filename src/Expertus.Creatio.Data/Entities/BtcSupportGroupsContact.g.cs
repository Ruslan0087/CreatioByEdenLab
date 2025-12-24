#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcSupportGroupsContact : BaseEntity
{
    public string? BtcName { get; set; }
    public string? BtcNotes { get; set; }
    public Guid? BtcSupportGroupId { get; set; }
    public BtcSupportGroupsContact? BtcSupportGroup { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
