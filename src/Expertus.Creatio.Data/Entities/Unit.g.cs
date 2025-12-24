#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Unit : BaseLookup
{
    public string? ShortName { get; set; }
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
