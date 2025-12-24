#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record VwQueueSysSchema : BaseEntity
{
    public string? Name { get; set; }
    public string? Caption { get; set; }
    public override string ToString() => Caption!;
}
#nullable disable
