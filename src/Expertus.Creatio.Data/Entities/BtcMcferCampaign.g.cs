#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcMcferCampaign : BaseEntity
{
    public string? BtcName { get; set; }
    public string? BtcNotes { get; set; }
    public Guid BtcCampaniaTypeId { get; set; }
    public Guid? BtcCampaniaType2Id { get; set; }
    public Guid BtcCampaniaStageId { get; set; }
    public int BtcCampaniaLifeTime { get; set; }
    public int BtcRingLifeTime { get; set; }
    public Guid? BtcCampaniaResponsibleId { get; set; }
    public string? BtcCampaniaDescription { get; set; }
    public bool BtcAllowDemo { get; set; }
    public bool BtcAllowGP { get; set; }
    public bool BtcHandRing { get; set; }
    public int BtcMaxNoCall { get; set; }
    public int BtcMaxReapeatedCall { get; set; }
    public bool BtcLimit { get; set; }
    public Guid BtcPriorityId { get; set; }
    public int BtcCampaniaDayLimit { get; set; }
    public TimeSpan? BtcStartCampaniaDate { get; set; }
    public DateTime? BtcFinishCampaniaDate { get; set; }
    public int BtcStartHour { get; set; }
    public int BtcStartMinutes { get; set; }
    public int BtcFinishHour { get; set; }
    public int BtcFinishMinutes { get; set; }
    public bool BtcCloseLeadEndMonth { get; set; }
    public bool BtcAddLeadsCorporateClient { get; set; }
    public BtcCampaniaTypeLook? BtcCampaniaType { get; set; }
    public BtcCampaniaTypeLook2? BtcCampaniaType2 { get; set; }
    public BtcCampaniaStageLook? BtcCampaniaStage { get; set; }
    public Contact? BtcCampaniaResponsible { get; set; }
    public BtcBtcPriorityLook? BtcPriority { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
