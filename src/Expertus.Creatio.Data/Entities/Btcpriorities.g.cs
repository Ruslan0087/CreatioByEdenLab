#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Btcpriorities : BaseEntity
{
    public string BtcName { get; set; } = null!;
    public string? BtcNotes { get; set; }
    public override string ToString() => BtcName;
}
#nullable disable
