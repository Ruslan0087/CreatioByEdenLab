#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BulkEmailThrottlingMode : BaseLookup
{
    public int Code { get; set; }
    public override string ToString() => Name;
}
#nullable disable
