#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ChatQueue : BaseEntity
{
    public string? Name { get; set; }
    public Guid? OperatorRoutingRuleId { get; set; }
    public int SimultaneousChats { get; set; }
    public int ChatTimeout { get; set; }
    public int TimeToWaitInQueue { get; set; }
    public OperatorRoutingRules? OperatorRoutingRule { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
