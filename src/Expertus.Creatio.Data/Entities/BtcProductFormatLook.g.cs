#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductFormatLook : BaseLookup
{
    public string? BtcProductVersionCode { get; set; }
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
