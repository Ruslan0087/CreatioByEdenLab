#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ContactCareer : BaseEntity
{
    public Guid ContactId { get; set; }
    public Guid? AccountId { get; set; }
    public Guid? DepartmentId { get; set; }
    public Guid? JobId { get; set; }
    public string? JobTitle { get; set; }
    public bool Primary { get; set; }
    public bool Current { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public Guid? JobChangeReasonId { get; set; }
    public string? Description { get; set; }
    public Guid? DecisionRoleId { get; set; }
    public Contact? Contact { get; set; }
    public Account? Account { get; set; }
    public Department? Department { get; set; }
    public Job? Job { get; set; }
    public JobChangeReason? JobChangeReason { get; set; }
    public ContactDecisionRole? DecisionRole { get; set; }
}
#nullable disable
