#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Event : BaseEntity
{
    public string Name { get; set; } = null!;
    public Guid TypeId { get; set; }
    public Guid OwnerId { get; set; }
    public Guid StatusId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Goal { get; set; }
    public Guid? TerritoryId { get; set; }
    public Guid? IndustryId { get; set; }
    public string? ActualResponse { get; set; }
    public decimal PrimaryBudgetedCost { get; set; }
    public decimal PrimaryExpectedRevenue { get; set; }
    public decimal PrimaryActualCost { get; set; }
    public decimal PrimaryActualRevenue { get; set; }
    public string? Notes { get; set; }
    public DateTime? LastActualizeDate { get; set; }
    public int RecipientCount { get; set; }
    public Guid? ActualizeStatusId { get; set; }
    public Guid? CampaignId { get; set; }
    public Guid? SegmentsStatusId { get; set; }
    public EventType? Type { get; set; }
    public Contact? Owner { get; set; }
    public EventStatus? Status { get; set; }
    public Territory? Territory { get; set; }
    public AccountIndustry? Industry { get; set; }
    public SegmentStatus? ActualizeStatus { get; set; }
    public Campaign? Campaign { get; set; }
    public SegmentStatus? SegmentsStatus { get; set; }

    public override string ToString() => Name;
}
#nullable disable
