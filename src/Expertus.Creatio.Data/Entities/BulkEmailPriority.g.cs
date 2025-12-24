#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailPriority : BaseLookup
{
    public int Priority { get; set; }
    public override string ToString() => Name;
}
#nullable disable
