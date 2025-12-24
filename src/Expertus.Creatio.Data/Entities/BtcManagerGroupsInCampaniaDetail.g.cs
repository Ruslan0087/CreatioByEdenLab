#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcManagerGroupsInCampaniaDetail : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid? BtcBtcMcferCampaignId { get; set; }
    public Guid? BtcManagerGroupId { get; set; }
    public BtcMcferCampaign? BtcBtcMcferCampaign { get; set; }
    public BtcUsersGroupLookup? BtcManagerGroup { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
