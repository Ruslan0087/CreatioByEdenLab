#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlEmailCampaignTemplate : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Filter { get; set; }
    public Guid ChannelId { get; set; }
    public EdlEmailCampaignChannel? Channel { get; set; }

    public override string ToString() => Name;
}
#nullable disable
