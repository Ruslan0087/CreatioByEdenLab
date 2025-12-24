#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcProductsInCampania : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid BtcBtcMcferCampaignId { get; set; }
    public Guid? BtcProductId { get; set; }
    public BtcMcferCampaign? BtcBtcMcferCampaign { get; set; }
    public Product? BtcProduct { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
