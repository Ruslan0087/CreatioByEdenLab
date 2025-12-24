#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record Product : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Code { get; set; }
    public Guid? UnitId { get; set; }
    public Guid? CurrencyId { get; set; }
    public decimal Price { get; set; }
    public Guid? TaxId { get; set; }
    public string? URL { get; set; }
    public Guid? TypeId { get; set; }
    public bool Active { get; set; }
    public Guid? OwnerId { get; set; }
    public string? Description { get; set; }
    public Guid? ProductSourceId { get; set; }
    public string? Notes { get; set; }
    public Guid? PictureId { get; set; }
    public bool IsArchive { get; set; }
    public Guid CategoryId { get; set; }
    public Guid? TradeMarkId { get; set; }
    public string? GeneralConditions { get; set; }
    public Guid? BtcGoodsId { get; set; }
    public Guid? BtcMainProductTypeId { get; set; }
    public string? BtcFullName { get; set; }
    public Guid? BtcVATId { get; set; }
    public Guid? BtcLeadProductId { get; set; }
    public Guid? BtcTypeDeliveryForGiftId { get; set; }
    public Guid? BtcProductFormatId { get; set; }
    public string? BtcMainProductCode { get; set; }
    public Guid? BtcSeminarFormatId { get; set; }
    public Guid? BtcProductTypeId { get; set; }
    public Guid? BtcFormatProductId { get; set; }
    public Guid? BtcMainProduct2Id { get; set; }
    public bool BtcOperatorDemo { get; set; }
    public int BtcLimitUcd { get; set; }
    public int BtcPeriodUcd { get; set; }
    public int BtcPeriodOperatorDD { get; set; }
    public DateTime? BtcSeminarDate { get; set; }
    public int BtcPeriodClientDD { get; set; }
    public int BtcPeriodClientUcd { get; set; }
    public int BtcLimitClientUcd { get; set; }
    public bool BtcClientDemo { get; set; }
    public string? BtcNomenclatureCode { get; set; }
    public string? ShortDescription { get; set; }
    public string? Benefits { get; set; }
    public string? BtcGuid1C { get; set; }
    public string? BtcProductTypeIdFor1C { get; set; }
    public string? EdlShortName { get; set; }
    public Guid? EdlProgramStatusId { get; set; }
    public int EdlOnlineStoreCode { get; set; }
    public Unit? Unit { get; set; }
    public Currency? Currency { get; set; }
    public Tax? Tax { get; set; }
    public ProductType? Type { get; set; }
    public Contact? Owner { get; set; }
    public ProductSource? ProductSource { get; set; }
    public SysImage? Picture { get; set; }
    public ProductCategory? Category { get; set; }
    public TradeMark? TradeMark { get; set; }
    public BtcGoods? BtcGoods { get; set; }
    public BtcMainProductType? BtcMainProductType { get; set; }
    public BtcVAT? BtcVAT { get; set; }
    public Product? BtcLeadProduct { get; set; }
    public BtcTypeDeliveryForGift? BtcTypeDeliveryForGift { get; set; }
    public BtcProductFormatLook? BtcProductFormat { get; set; }
    public BtcSeminarFormatLook? BtcSeminarFormat { get; set; }
    public BtcProductType2Look? BtcProductType { get; set; }
    public BtcProductFormatLook? BtcFormatProduct { get; set; }
    public Product? BtcMainProduct2 { get; set; }
    public EdlProgramStatus? EdlProgramStatus { get; set; }

    public override string ToString() => Name;
}
#nullable disable
