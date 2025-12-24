#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ServiceItem : BaseEntity, ISoftDeleteEntity
{
    public string Name { get; set; } = null!;
    public Guid StatusId { get; set; }
    public int ReactionTimeValue { get; set; }
    public Guid ReactionTimeUnitId { get; set; }
    public int SolutionTimeValue { get; set; }
    public Guid SolutionTimeUnitId { get; set; }
    public Guid CaseCategoryId { get; set; }
    public string? Notes { get; set; }
    public string? ReactionTime { get; set; }
    public string? SolutionTime { get; set; }
    public Guid? OwnerId { get; set; }
    public Guid? CalendarId { get; set; }
    public Guid? CategoryId { get; set; }
    public ServiceStatus? Status { get; set; }
    public TimeUnit? ReactionTimeUnit { get; set; }
    public TimeUnit? SolutionTimeUnit { get; set; }
    public CaseCategory? CaseCategory { get; set; }
    public Contact? Owner { get; set; }
    public Calendar? Calendar { get; set; }
    public ServiceCategory? Category { get; set; }
    public bool RecordInactive { get; set; }

    public override string ToString() => Name;
}
#nullable disable
