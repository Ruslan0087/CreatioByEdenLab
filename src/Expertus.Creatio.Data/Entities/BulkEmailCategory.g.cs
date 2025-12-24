#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailCategory : BaseLookup
{
    public string? Code { get; set; }
    public override string ToString() => Name;
}
#nullable disable
