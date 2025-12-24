#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcScoringEvent : BaseEntity
{
    public string? BtcName { get; set; }
    public Guid? BtcBtcprioritiesId { get; set; }
    public Guid? BtcMarketingEventId { get; set; }
    public Guid? BtcMainProductTypeId { get; set; }
    public int BtcRatio { get; set; }
    public Btcpriorities? BtcBtcpriorities { get; set; }
    public BtcCampaniaEventLook? BtcMarketingEvent { get; set; }
    public BtcMainProductType? BtcMainProductType { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
