#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Tax : BaseLookup
{
    public decimal Percent { get; set; }
    public override string ToString() => Name;
}
#nullable disable
