#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseCase : BaseEntity
{
    public string? Number { get; set; }
    public DateTime RegisteredOn { get; set; }
    public string Subject { get; set; } = null!;
    public string? Symptoms { get; set; }
    public Guid? OwnerId { get; set; }
    public DateTime? ResponseDate { get; set; }
    public DateTime? SolutionDate { get; set; }
    public Guid StatusId { get; set; }
    public string? Notes { get; set; }
    public Guid? PriorityId { get; set; }
    public Guid? OriginId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? ContactId { get; set; }
    public Guid? GroupId { get; set; }
    public DateTime? RespondedOn { get; set; }
    public DateTime? FirstSolutionProvidedOn { get; set; }
    public DateTime? SolutionProvidedOn { get; set; }
    public DateTime? ClosureDate { get; set; }
    public Guid? ClosureCodeId { get; set; }
    public string? Solution { get; set; }
    public Guid? SatisfactionLevelId { get; set; }
    public Guid? CategoryId { get; set; }
    public bool ResponseOverdue { get; set; }
    public bool SolutionOverdue { get; set; }
    public string? SatisfactionLevelComment { get; set; }
    public decimal SolutionRemains { get; set; }
    public Contact? Owner { get; set; }
    public CaseStatus? Status { get; set; }
    public CasePriority? Priority { get; set; }
    public CaseOrigin? Origin { get; set; }
    public Account? Account { get; set; }
    public Contact? Contact { get; set; }
    public SysAdminUnit? Group { get; set; }
    public ClosureCode? ClosureCode { get; set; }
    public SatisfactionLevel? SatisfactionLevel { get; set; }
    public CaseCategory? Category { get; set; }

    public override string ToString() => Number!;
}
#nullable disable
