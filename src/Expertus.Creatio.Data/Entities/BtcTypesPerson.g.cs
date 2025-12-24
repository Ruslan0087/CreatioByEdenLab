#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcTypesPerson : BaseEntity
{
    public string? Name { get; set; }
    public string? BtcGuid1C { get; set; }
    public override string ToString() => Name!;
}
#nullable disable
