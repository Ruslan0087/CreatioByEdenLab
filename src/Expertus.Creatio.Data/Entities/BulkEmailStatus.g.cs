#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailStatus : BaseLookup
{
    public bool IsActive { get; set; }
    public override string ToString() => Name;
}
#nullable disable
