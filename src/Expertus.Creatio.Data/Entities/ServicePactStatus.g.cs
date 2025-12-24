#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ServicePactStatus : BaseLookup
{
    public bool IsActive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
