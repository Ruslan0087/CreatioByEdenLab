using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class AccountTests
{
    [Fact]
    public void Create_Should_CreateAccount()
    {
        // arrange
        var name = "test_name";
        var edrpou = "test_edrpou";

        // act
        var account = Account.Create(name, edrpou);

        // assert
        account.Id.Should().NotBeEmpty();
        account.Name.Should().Be(name);
        account.BtcEDRPOU1.Should().Be(edrpou);
    }

    [Fact]
    public void IsIndividualEntrepreneur_ShouldReturn_True_IfRightConditions()
    {
        // arrange
        var account = new Account
        {
            TypeId = DbConst.Accounts.Types.OurCompany,
            BtcTypesPersonLookupId = DbConst.Accounts.PersonTypes.IndividualEntrepreneur
        };

        // act
        var result = account.IsIndividualEntrepreneur();

        // assert
        result.Should().BeTrue();
    }
    
    [Fact]
    public void IsLimitedLiabilityCompany_ShouldReturn_True_IfRightConditions()
    {
        // arrange
        var account = new Account
        {
            TypeId = DbConst.Accounts.Types.OurCompany,
            BtcTypesPersonLookupId = Guid.NewGuid()
        };

        // act
        var result = account.IsLimitedLiabilityCompany();

        // assert
        result.Should().BeTrue();
    }
}
