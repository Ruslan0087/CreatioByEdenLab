#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcCellInTheStore : BaseLookup
{
    public string? BtcCode { get; set; }
    public override string ToString() => Name;
}
#nullable disable
