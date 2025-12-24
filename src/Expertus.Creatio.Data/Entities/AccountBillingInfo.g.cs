#nullable enable
namespace Expertus.Creatio.Data.Entities;

public partial record AccountBillingInfo : BaseLookup
{
    public Guid? AccountId { get; set; }
    public Guid? CountryId { get; set; }
    public string? BillingInfo { get; set; }
    public Guid? AccountManagerId { get; set; }
    public Guid? ChiefAccountantId { get; set; }
    public string? LegalUnit { get; set; }
    public string? BtcBank { get; set; }
    public string BtcAccountNumber { get; set; } = null!;
    public string? BtcCurrency { get; set; }
    public string? BtcMFO { get; set; }
    public string? BtcTaxSystem { get; set; }
    public string? BtcVOsobi { get; set; }
    public string? BtcDieNaPidstavi { get; set; }
    public string? BtcGuid1C { get; set; }
    public Guid? BtcBankLookupId { get; set; }
    public string? EdlPosition { get; set; }
    public string? EdlSignatory { get; set; }
    public bool EdlIsMain { get; set; }
    public Account? Account { get; set; }
    public Country? Country { get; set; }
    public Contact? AccountManager { get; set; }
    public Contact? ChiefAccountant { get; set; }
    public BtcBank? BtcBankLookup { get; set; }

    public override string ToString() => Name;
}
#nullable disable
