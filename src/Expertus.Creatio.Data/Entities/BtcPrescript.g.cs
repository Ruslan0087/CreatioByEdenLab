#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcPrescript : BaseEntity
{
    public string? BtcName { get; set; }
    public string? BtcNotes { get; set; }
    public DateTime? BtcDate { get; set; }
    public Guid? BtcPriceTypeId { get; set; }
    public DateTime? BtcPriceStartDate { get; set; }
    public DateTime? BtcPriceEndDate { get; set; }
    public string? BtcDescription { get; set; }
    public Guid? BtcResponsibleId { get; set; }
    public Guid? BtcOrderStageId { get; set; }
    public Guid? BtcActionRecipientId { get; set; }
    public Guid? BtcOrderManagerGroupId { get; set; }
    public Guid? BtcActionTypeId { get; set; }
    public Guid? BtcOrderId { get; set; }
    public Guid? BtcActionRecipientContactId { get; set; }
    public int BtcDiscountMonthes { get; set; }
    public decimal BtcDiscount { get; set; }
    public DateTime? BtcLotValidityDate { get; set; }
    public Guid? BtcAudienceId { get; set; }
    public bool BtcSet { get; set; }
    public Guid? BtcSetListId { get; set; }
    public string? BtcMarketingPromotion { get; set; }
    public string? BtcSubscriptionPeriodsText { get; set; }
    public BtcPriceType? BtcPriceType { get; set; }
    public Contact? BtcResponsible { get; set; }
    public BtcOrderStageLookup? BtcOrderStage { get; set; }
    public Account? BtcActionRecipient { get; set; }
    public BtcUsersGroupLookup? BtcOrderManagerGroup { get; set; }
    public BtcProductPromoType? BtcActionType { get; set; }
    public Order? BtcOrder { get; set; }
    public Contact? BtcActionRecipientContact { get; set; }
    public BtcAudienceLookup? BtcAudience { get; set; }
    public BtcSetListLookup? BtcSetList { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
