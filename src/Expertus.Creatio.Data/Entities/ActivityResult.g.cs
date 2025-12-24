#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ActivityResult : BaseLookup
{
    public Guid CategoryId { get; set; }
    public bool BusinessProcessOnly { get; set; }
    public ActivityResultCategory? Category { get; set; }

    public override string ToString() => Name;
}
#nullable disable
