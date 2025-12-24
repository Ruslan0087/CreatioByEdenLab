namespace Expertus.Creatio.Data.Entities;

public partial record Lead
{
    public ICollection<Activity> Activities { get; set; } = null!;

    public void Disqualify(Guid disqualifyReasonId)
    {
        QualifyStatusId = DbConst.Leads.QualifyStatuses.QualificationNotPassed;
        LeadDisqualifyReasonId = disqualifyReasonId;
    }

    public void EnrichWithContact(Contact? contact)
    {
        QualifiedContact = contact;
        QualifiedContactId = contact?.Id;
        Contact = contact?.Name;
        Email = contact?.Email;
        MobilePhone = contact?.MobilePhone;
        BtcString1 = contact?.BtcPINCode;
        JobId = contact?.JobId;
        BtcCorporateClient = contact?.BtcCorporateClient ?? false;
        BtcBitrixId = int.TryParse(contact?.BtcBitrixId, out var bId) ? bId : 0;
    }

    public void EnrichWithAccount(Account? account)
    {
        QualifiedAccount = account;
        QualifiedAccountId = account?.Id;
        Account = account?.Name;
        BtcContragentPin = account?.BtcPIN;
    }

    public void SetCampaign(BtcMcferCampaign? campaign)
    {
        BtcCampaniyaTypeId = campaign?.BtcCampaniaTypeId;
        BtcCampaniyaSubtypeId = campaign?.BtcCampaniaType2Id;
    }

    public void ClearCampaign()
    {
        BtcCampaniyaTypeId = null;
        BtcCampaniyaSubtypeId = null;
    }

    public Order CreateOrder()
    {
        return new Order
        {
            AccountId = QualifiedAccountId,
            ContactId = QualifiedContactId,
            BtcDateFrom = DateTime.UtcNow,
            BtcLead = this,
            BtcContactEmailLook = QualifiedContact?.Communications
                .FirstOrDefault(x => x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)
        };
    }
}
