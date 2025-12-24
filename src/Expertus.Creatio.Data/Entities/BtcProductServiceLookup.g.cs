#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductServiceLookup : BaseLookup
{
    public string? BtcServiceCode { get; set; }
    public override string ToString() => Name;
}
#nullable disable
