#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysFileContentStorage : BaseLookup
{
    public string TypeName { get; set; } = null!;
    public string? Code { get; set; }
    public override string ToString() => Name;
}
#nullable disable
