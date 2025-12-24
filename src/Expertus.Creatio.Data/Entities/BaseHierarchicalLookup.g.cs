#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BaseHierarchicalLookup : BaseLookup
{
    public Guid? ParentId { get; set; }
    public BaseHierarchicalLookup? Parent { get; set; }

    public override string ToString() => Name;
}
#nullable disable
