#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SysNumberFormat : BaseLookup
{
    public string? DecimalSeparator { get; set; }
    public string? ThousandSeparator { get; set; }
    public override string ToString() => Name;
}
#nullable disable
