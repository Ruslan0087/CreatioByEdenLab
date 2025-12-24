namespace Expertus.Creatio.Data.Entities;

public partial record Account
{
    public ICollection<Order> Orders { get; set; } = null!;

    public static Account Create(string name, string edrpou)
    {
        return new Account
        {
            Id = Guid.NewGuid(),
            Name = name,
            BtcEDRPOU1 = edrpou
        };
    }

    public bool IsIndividualEntrepreneur()
    {
        return TypeId == DbConst.Accounts.Types.OurCompany &&
            BtcTypesPersonLookupId == DbConst.Accounts.PersonTypes.IndividualEntrepreneur;
    }

    public bool IsLimitedLiabilityCompany()
    {
        return TypeId == DbConst.Accounts.Types.OurCompany &&
            BtcTypesPersonLookupId != DbConst.Accounts.PersonTypes.IndividualEntrepreneur;
    }

    public void SetPinCode(string pinCode)
    {
        BtcPIN = pinCode;
    }
}
