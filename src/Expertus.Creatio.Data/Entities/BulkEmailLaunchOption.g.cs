#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailLaunchOption : BaseLookup
{
    public Guid? CategoryId { get; set; }
    public BulkEmailCategory? Category { get; set; }

    public override string ToString() => Name;
}
#nullable disable
