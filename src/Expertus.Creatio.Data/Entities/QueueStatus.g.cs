#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record QueueStatus : BaseLookup
{
    public bool IsInitial { get; set; }
    public bool IsFinal { get; set; }
    public override string ToString() => Name;
}
#nullable disable
