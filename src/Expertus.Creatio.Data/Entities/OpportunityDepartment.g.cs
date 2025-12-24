#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record OpportunityDepartment : BaseLookup
{
    public Guid? SysAdminUnitId { get; set; }
    public Guid? SalesDirectorId { get; set; }
    public SysAdminUnit? SysAdminUnit { get; set; }
    public Contact? SalesDirector { get; set; }

    public override string ToString() => Name;
}
#nullable disable
