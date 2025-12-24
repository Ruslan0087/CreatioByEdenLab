#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductType2Look : BaseLookup
{
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name;
}
#nullable disable
