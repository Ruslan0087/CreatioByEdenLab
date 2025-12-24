namespace Expertus.Creatio.Data.Entities;

public partial record ContactCommunication
{
    public ICollection<ComTypebyCommunication> ComTypeByCommunications { get; set; } = null!;

    public static ContactCommunication CreateMobilePhone(Guid contactId, string number, bool primary = false)
    {
        return new ContactCommunication
        {
            ContactId = contactId,
            CommunicationTypeId = DbConst.Communication.Types.MobilePhone,
            Number = number,
            Primary = primary
        };
    }
}
