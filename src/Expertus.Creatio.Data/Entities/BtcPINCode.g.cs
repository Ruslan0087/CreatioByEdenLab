#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcPINCode : BaseLookup
{
    public int BtcCode { get; set; }
    public string? BtcPinCode { get; set; }
    public override string ToString() => Name;
}
#nullable disable
