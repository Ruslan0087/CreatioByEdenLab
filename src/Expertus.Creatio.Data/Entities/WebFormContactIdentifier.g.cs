#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record WebFormContactIdentifier : BaseLookup
{
    public Guid SysProcessId { get; set; }
    public VwProcessLib? SysProcess { get; set; }

    public override string ToString() => Name;
}
#nullable disable
