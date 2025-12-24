#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record TimeUnit : BaseLookup
{
    public int Position { get; set; }
    public string Code { get; set; } = null!;
    public override string ToString() => Name;
}
#nullable disable
