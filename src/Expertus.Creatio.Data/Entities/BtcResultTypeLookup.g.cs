#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcResultTypeLookup : BaseLookup
{
    public bool BtcOnlySystem { get; set; }
    public override string ToString() => Name;
}
#nullable disable
