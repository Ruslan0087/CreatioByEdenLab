#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Campaign : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid CampaignStatusId { get; set; }
    public string? TargetDescription { get; set; }
    public int TargetTotal { get; set; }
    public int TargetAchieve { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid OwnerId { get; set; }
    public string? UtmCampaign { get; set; }
    public DateTime? NextFireTime { get; set; }
    public int FirePeriod { get; set; }
    public Guid? CampaignSchemaUId { get; set; }
    public Guid? ScheduledStartModeId { get; set; }
    public Guid? ScheduledStopModeId { get; set; }
    public DateTime? ScheduledStartDate { get; set; }
    public DateTime? ScheduledStopDate { get; set; }
    public DateTime? PrevExecutedOn { get; set; }
    public Guid? TypeId { get; set; }
    public Guid? SegmentsStatusId { get; set; }
    public string? Notes { get; set; }
    public string? SchemaData { get; set; }
    public decimal TargetPercent { get; set; }
    public bool InProgress { get; set; }
    public CampaignStatus? CampaignStatus { get; set; }
    public Contact? Owner { get; set; }
    public CampaignScheduledMode? ScheduledStartMode { get; set; }
    public CampaignScheduledMode? ScheduledStopMode { get; set; }
    public CampaignType? Type { get; set; }
    public SegmentStatus? SegmentsStatus { get; set; }

    public override string ToString() => Name;
}
#nullable disable
