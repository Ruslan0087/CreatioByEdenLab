#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailType : BaseLookup
{
    public bool IsSignable { get; set; }
    public override string ToString() => Name;
}
#nullable disable
