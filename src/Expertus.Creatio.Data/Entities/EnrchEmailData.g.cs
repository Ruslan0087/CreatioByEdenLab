#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EnrchEmailData : BaseEntity
{
    public string? JsonData { get; set; }
    public string? Hash { get; set; }
    public string? Status { get; set; }
    public override string ToString() => Hash!;
}
#nullable disable
