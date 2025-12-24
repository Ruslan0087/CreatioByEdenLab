#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record ActivityCategory : BaseLookup
{
    public Guid ActivityTypeId { get; set; }
    public ActivityType? ActivityType { get; set; }

    public override string ToString() => Name;
}
#nullable disable
