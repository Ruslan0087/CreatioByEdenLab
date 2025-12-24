#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysLanguage : BaseCodeLookup
{
    public bool IsUsed { get; set; }
    public Guid? SysCultureDefId { get; set; }
    public override string ToString() => Name;
}
#nullable disable
