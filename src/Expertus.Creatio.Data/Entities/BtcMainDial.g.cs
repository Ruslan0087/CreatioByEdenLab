#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record BtcMainDial : BaseEntity
{
    public string? BtcName { get; set; }
    public string? BtcComponentAccessCode { get; set; }
    public int BtcPeriodPlus { get; set; }
    public int BtcPeriod { get; set; }
    public decimal BtcOldPrice { get; set; }
    public decimal BtcCost { get; set; }
    public decimal BtcNumber { get; set; }
    public Guid? BtcLotUnitId { get; set; }
    public Guid? BtcNomenclatureId { get; set; }
    public Guid? BtcLotVNaboreId { get; set; }
    public int BtcInterval { get; set; }
    public decimal BtcSumPDV { get; set; }
    public Guid? BtcPDVId { get; set; }
    public decimal BtcPriceWithPDV { get; set; }
    public decimal BtcDiscountSum { get; set; }
    public int BtcNacinca1 { get; set; }
    public decimal BtcNacinca2 { get; set; }
    public int BtcDiscountPercentage { get; set; }
    public Guid? BtcPrescriptId { get; set; }
    public decimal BtcLotSum { get; set; }
    public string? BtcCoolShopText { get; set; }
    public string? BtcSubscribeShopText { get; set; }
    public Guid? BtcComplectTypeId { get; set; }
    public string? BtcLotShop { get; set; }
    public DateTime? BtcLotTerm1 { get; set; }
    public DateTime? BtcLotTerm2 { get; set; }
    public Guid? BtcMainDialBaseId { get; set; }
    public Unit? BtcLotUnit { get; set; }
    public Product? BtcNomenclature { get; set; }
    public BtcLot? BtcLotVNabore { get; set; }
    public BtcVAT? BtcPDV { get; set; }
    public BtcPrescript? BtcPrescript { get; set; }
    public BtcComplectTypeLookup? BtcComplectType { get; set; }
    public BtcMainDial? BtcMainDialBase { get; set; }

    public override string ToString() => BtcName!;
}
#nullable disable
