#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseCodeLookup : BaseLookup
{
    public string Code { get; set; } = null!;
    public override string ToString() => Name;
}
#nullable disable
