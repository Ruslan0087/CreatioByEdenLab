#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record SegmentStatus : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Description { get; set; }
    public override string ToString() => Name;
}
#nullable disable
