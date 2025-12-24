#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcCampaniaEventsDetail : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcMcferCampaignId { get; set; }
    public Guid? BtcCampaniaEventId { get; set; }
    public BtcMcferCampaign? BtcBtcMcferCampaign { get; set; }
    public BtcCampaniaEventLook? BtcCampaniaEvent { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
