#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record OperatorRoutingRules : BaseLookup
{
    public string? Code { get; set; }
    public override string ToString() => Name;
}
#nullable disable
