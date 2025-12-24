#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ServiceStatus : BaseLookup
{
    public bool Active { get; set; }
    public override string ToString() => Name;
}
#nullable disable
