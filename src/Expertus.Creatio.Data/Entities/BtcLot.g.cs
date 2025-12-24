#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcLot : BaseEntity
{
    public string BtcLotName { get; set; } = null!;
    public string? BtcNotes { get; set; }
    public Guid? BtcLotResponsibleId { get; set; }
    public bool BtcLotAction { get; set; }
    public Guid? BtcActionTypeId { get; set; }
    public Guid? BtcActionTermId { get; set; }
    public DateTime? BtcLotStartDateAction { get; set; }
    public DateTime? BtcLotFinishDateAction { get; set; }
    public DateTime? BtcLotFStartDatePayment { get; set; }
    public DateTime? BtcLotFinishDatePayment2 { get; set; }
    public DateTime? BtcLotFinishDatePaymentGP1 { get; set; }
    public DateTime? BtcLotFinishDatePaymentGP2 { get; set; }
    public DateTime? BtcLotStartDateSales { get; set; }
    public DateTime? BtcLotFinishDateSales { get; set; }
    public decimal BtcLotSum { get; set; }
    public decimal BtcLotDiscount { get; set; }
    public decimal BtcLotSumWithDiscount { get; set; }
    public DateTime? BtcLotTerm1 { get; set; }
    public DateTime? BtcLotTerm2 { get; set; }
    public Guid? BtcLotShopId { get; set; }
    public bool BtcLotSpecial { get; set; }
    public Guid? BtcLotNakazId { get; set; }
    public string? BtcPriceList { get; set; }
    public Guid? BtcOrderStageId { get; set; }
    public bool BtcCoolShop { get; set; }
    public bool BtcSubscribeShop { get; set; }
    public Guid BtcLotTypeId { get; set; }
    public bool BtcSet { get; set; }
    public Guid? BtcComplectTypeId { get; set; }
    public bool BtcArchival { get; set; }
    public Guid? BtcLotBaseId { get; set; }
    public int OnlineStoreCode { get; set; }
    public int AdditionalMultiAccessAmount { get; set; }
    public Contact? BtcLotResponsible { get; set; }
    public BtcTypeOfAction? BtcActionType { get; set; }
    public BtcActionConditionLook? BtcActionTerm { get; set; }
    public BtcCellInTheStore? BtcLotShop { get; set; }
    public BtcPrescript? BtcLotNakaz { get; set; }
    public BtcOrderStageLookup? BtcOrderStage { get; set; }
    public BtcPriceType? BtcLotType { get; set; }
    public BtcComplectTypeLookup? BtcComplectType { get; set; }
    public BtcLot? BtcLotBase { get; set; }

    public override string ToString() => BtcLotName;
}
#nullable disable
