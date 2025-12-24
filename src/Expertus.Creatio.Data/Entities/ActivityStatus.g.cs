#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ActivityStatus : BaseCodeLookup
{
    public bool Finish { get; set; }
    public override string ToString() => Name;
}
#nullable disable
