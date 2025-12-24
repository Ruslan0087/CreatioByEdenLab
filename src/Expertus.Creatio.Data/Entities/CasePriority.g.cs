#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record CasePriority : BaseLookup
{
    public int Priority { get; set; }
    public Guid? ImageId { get; set; }
    public int ReactionTimeValue { get; set; }
    public Guid? ReactionTimeUnitId { get; set; }
    public int SolutionTimeValue { get; set; }
    public Guid? SolutionTimeUnitId { get; set; }
    public SysImage? Image { get; set; }
    public TimeUnit? ReactionTimeUnit { get; set; }
    public TimeUnit? SolutionTimeUnit { get; set; }

    public override string ToString() => Name;
}
#nullable disable
