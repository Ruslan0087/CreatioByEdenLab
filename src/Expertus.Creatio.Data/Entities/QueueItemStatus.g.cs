#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record QueueItemStatus : BaseLookup
{
    public bool IsFinal { get; set; }
    public override string ToString() => Name;
}
#nullable disable
