#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record QueueUpdateFrequency : BaseLookup
{
    public int Frequency { get; set; }
    public override string ToString() => Name;
}
#nullable disable
