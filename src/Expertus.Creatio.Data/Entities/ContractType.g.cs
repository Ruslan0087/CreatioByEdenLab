#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ContractType : BaseLookup
{
    public bool IsSlave { get; set; }
    public override string ToString() => Name;
}
#nullable disable
