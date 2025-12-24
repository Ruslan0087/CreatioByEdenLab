#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcLotOrganization : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcLotId { get; set; }
    public Guid? BtcOrganizationId { get; set; }
    public bool IsOnlineSaleAllowed { get; set; }
    public BtcLot? BtcBtcLot { get; set; }
    public Account? BtcOrganization { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
