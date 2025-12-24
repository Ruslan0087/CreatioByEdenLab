#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record LeadSource : BaseLookup
{
    public Guid LeadMediumId { get; set; }
    public LeadMedium? LeadMedium { get; set; }

    public override string ToString() => Name;
}
#nullable disable
