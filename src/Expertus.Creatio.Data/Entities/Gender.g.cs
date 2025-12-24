#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Gender : BaseLookup
{
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
