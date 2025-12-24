#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcManagersInCampania : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcMcferCampaignId { get; set; }
    public Guid? BtcManagerInCampaniaId { get; set; }
    public Guid? BtcPrioritetInManagerId { get; set; }
    public int BtcLimitInManager { get; set; }
    public int BtcFactPutIntoWork { get; set; }
    public int BtcChimeCallPerDay { get; set; }
    public BtcMcferCampaign? BtcBtcMcferCampaign { get; set; }
    public Contact? BtcManagerInCampania { get; set; }
    public BtcBtcPriorityLook? BtcPrioritetInManager { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
