#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Calendar : BaseHierarchicalLookup
{
    public Guid TimeZoneId { get; set; }
    public int Depth { get; set; }
    public bool AroundClock { get; set; }
    public bool WithoutDayOff { get; set; }
    public Guid? UserId { get; set; }
    public TimeZone? TimeZone { get; set; }
    public SysAdminUnit? User { get; set; }

    public override string ToString() => Name;
}
#nullable disable
