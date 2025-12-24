#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record EdlCampaignParameterInMailing : BaseEntity
{
    public Guid? EmailCampaignId { get; set; }
    public string? MailingId { get; set; }
    public DateTime StartDate { get; set; }
    public Guid? LotId { get; set; }
    public string? Campaign { get; set; }
    public Guid? SysModuleReportId { get; set; }
    public EdlEmailCampaign? EmailCampaign { get; set; }
    public BtcLot? Lot { get; set; }
    public SysModuleReport? SysModuleReport { get; set; }

    public override string ToString() => MailingId!;
}
#nullable disable
