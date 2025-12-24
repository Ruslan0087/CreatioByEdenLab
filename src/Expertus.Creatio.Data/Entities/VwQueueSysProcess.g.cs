#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwQueueSysProcess : BaseEntity
{
    public string? Name { get; set; }
    public string? Caption { get; set; }
    public bool IsMaxVersion { get; set; }
    public string? TagProperty { get; set; }
    public override string ToString() => Caption!;
}
#nullable disable
