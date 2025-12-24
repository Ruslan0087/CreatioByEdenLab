#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record OrderProduct : BaseProductEntry
{
    public Guid? OrderId { get; set; }
    public Guid? CurrencyId { get; set; }
    public decimal CurrencyRate { get; set; }
    public int BtcNumber { get; set; }
    public string? BtcFullName { get; set; }
    public Guid? BtcVATId { get; set; }
    public Guid? BtcLotId { get; set; }
    public string? BtcAccessCode { get; set; }
    public string? BtcUKD { get; set; }
    public Guid? BtcContactId { get; set; }
    public string? BtcContactEmail { get; set; }
    public DateTime? BtcDateStart { get; set; }
    public DateTime? BtcDateFinish { get; set; }
    public bool BtcSpecialIssue { get; set; }
    public Guid? BtcReceiver2Id { get; set; }
    public int BtcNacinca1 { get; set; }
    public decimal BtcNacinca2 { get; set; }
    public int BtcPeriodPlus { get; set; }
    public int BtcPeriod { get; set; }
    public int BtcInterval { get; set; }
    public Guid? BtcProductTypeId { get; set; }
    public bool BtcAction { get; set; }
    public Guid? BtcReceiverId { get; set; }
    public Guid? BtcContactEmailLookId { get; set; }
    public int BtcQuantityForCalc { get; set; }
    public decimal BtcAmountForCalc { get; set; }
    public decimal BtcTacAmountForCalc { get; set; }
    public int BtcNumberForCalc { get; set; }
    public Guid? BtcContractId { get; set; }
    public Guid? BtcDiplomReceiverId { get; set; }
    public decimal BtcPriceWithoutVAT { get; set; }
    public Guid? BtcUKDWithLinkId { get; set; }
    public bool BtcAddedFromProductSelection { get; set; }
    public string? BtcLotName { get; set; }
    public string? BtcLotTypeName { get; set; }
    public DateTime? BtcLotFinishDateSales { get; set; }
    public DateTime? BtcLotStartDateSales { get; set; }
    public Guid? ContractId { get; set; }
    public Order? Order { get; set; }
    public Currency? Currency { get; set; }
    public BtcVAT? BtcVAT { get; set; }
    public BtcLot? BtcLot { get; set; }
    public Contact? BtcContact { get; set; }
    public Account? BtcReceiver2 { get; set; }
    public BtcProductType2Look? BtcProductType { get; set; }
    public Contact? BtcReceiver { get; set; }
    public ContactCommunication? BtcContactEmailLook { get; set; }
    public Contract? BtcContract { get; set; }
    public Contact? BtcDiplomReceiver { get; set; }
    public BtcLicenses? BtcUKDWithLink { get; set; }
    public Contract? Contract { get; set; }

    public override string ToString() => Name!;
}
#nullable disable
