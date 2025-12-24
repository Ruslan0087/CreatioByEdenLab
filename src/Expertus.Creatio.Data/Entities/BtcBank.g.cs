#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcBank : BaseLookup
{
    public string? BtcEDRPOU { get; set; }
    public string? BtcCode { get; set; }
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
