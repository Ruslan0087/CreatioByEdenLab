#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ProductType : BaseLookup
{
    public bool IsService { get; set; }
    public Guid? CategoryId { get; set; }
    public ProductCategory? Category { get; set; }

    public override string ToString() => Name;
}
#nullable disable
