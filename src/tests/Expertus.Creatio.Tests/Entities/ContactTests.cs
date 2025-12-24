using Edenlab.Creatio.Abstractions.Exceptions;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3;

namespace Expertus.Creatio.Tests.Entities;

public class ContactTests
{
    [Fact]
    public void VerifyEmail_ShouldThrow_BusinessException_If_EmailVerification_IsEmpty()
    {
        // arrange
        var contact = new Contact();

        // act
        var action = () => contact.VerifyEmail();

        // assert
        action.Should().Throw<BusinessException>().Which.ErrorCode.Should().Be(ErrorCodes.Validation.ContactVerificationEmailEmpty);
    }

    [Theory]
    [InlineData("test@email.com", "verified@email.com")]
    public void VerifyEmail_ShouldSet_Email_And_Reset_EmailVerification(string currentEmail, string verifiedEmail)
    {
        // arrange
        var contact = new Contact
        {
            BtcEmailVerified = false,
            Email = currentEmail,
            BtcEmailVerification = verifiedEmail
        };

        // act
        contact.VerifyEmail();

        // assert
        contact.BtcEmailVerified.Should().BeTrue();
        contact.Email.Should().Be(verifiedEmail);
        contact.BtcEmailVerification.Should().BeEmpty();
    }

    [Fact]
    public void UpdateId3Directions_ShouldCreate_NewDirection_IfNotFound()
    {
        // arrange
        var id3Directions = new List<UserDirection>
        {
            new() { DirectionId = Guid.NewGuid(), IsSubscribed = true }
        }.ToList();
        var contact = new Contact { ContactDirections = new List<EdlDirectionInContact>() };

        // act
        contact.UpdateId3Directions(id3Directions);

        // assert
        contact.ContactDirections.Should().HaveCount(1);
        var newDirection = contact.ContactDirections.First();
        newDirection.DirectionId.Should().Be(id3Directions[0].DirectionId);
        newDirection.IsSubscribedToEmailNewsletter.Should().Be(id3Directions[0].IsSubscribed);
        newDirection.SubscriptionStatusSourceId.Should().Be(DbConst.SubscriptionStatusSources.Id3);
    }

    [Fact]
    public void UpdateId3Directions_ShouldSkip_Update_IfExisting_Subscription_Same_As_Id3()
    {
        // arrange
        var id3Directions = new List<UserDirection>
        {
            new() { DirectionId = Guid.NewGuid(), IsSubscribed = true }
        }.ToList();
        var contact = new Contact { ContactDirections = new List<EdlDirectionInContact>
        {
            new()
            {
                DirectionId = id3Directions[0].DirectionId,
                IsSubscribedToEmailNewsletter = id3Directions[0].IsSubscribed
            }
        } };
        var copyToTest = new List<EdlDirectionInContact>(contact.ContactDirections);

        // act
        contact.UpdateId3Directions(id3Directions);

        // assert
        contact.ContactDirections.Should().BeEquivalentTo(copyToTest);
    }

    [Fact]
    public void UpdateId3Directions_ShouldUpdate_Direction()
    {
        // arrange
        var id3Directions = new List<UserDirection>
        {
            new() { DirectionId = Guid.NewGuid(), IsSubscribed = true }
        }.ToList();
        var contact = new Contact { ContactDirections = new List<EdlDirectionInContact>
        {
            new()
            {
                DirectionId = id3Directions[0].DirectionId,
                IsSubscribedToEmailNewsletter = false
            }
        } };

        // act
        contact.UpdateId3Directions(id3Directions);

        // assert
        contact.ContactDirections.Should().HaveCount(1);
        var newDirection = contact.ContactDirections.First();
        newDirection.DirectionId.Should().Be(id3Directions[0].DirectionId);
        newDirection.IsSubscribedToEmailNewsletter.Should().Be(id3Directions[0].IsSubscribed);
        newDirection.SubscriptionStatusSourceId.Should().Be(DbConst.SubscriptionStatusSources.Id3);
    }

    [Fact]
    public void ActualizeAccountCareers_ShouldSet_Current_ToAll_Accounts_Except_Given()
    {
        // arrange
        var currentAccountId = Guid.NewGuid();
        var notCurrentAccountId = Guid.NewGuid();
        var contact = new Contact
        {
            Careers = new List<ContactCareer>
            {
                new()
                {
                    AccountId = currentAccountId,
                    Current = true,
                    Primary = true
                },
                new()
                {
                    AccountId = notCurrentAccountId,
                    Current = true,
                    Primary = true
                }
            }
        };

        // act
        contact.ActualizeAccountCareers(currentAccountId);

        // assert
        contact.Careers.First(x => x.AccountId == currentAccountId).Current.Should().BeTrue();
        contact.Careers.First(x => x.AccountId == currentAccountId).Primary.Should().BeTrue();
        contact.Careers.First(x => x.AccountId == notCurrentAccountId).Current.Should().BeFalse();
        contact.Careers.First(x => x.AccountId == notCurrentAccountId).Primary.Should().BeFalse();
    }

    [Fact]
    public void UpdateContactAccount_ShouldUpdate_AccountId()
    {
        // arrange
        var currentAccount = new Account
        {
            Id = Guid.NewGuid()
        };
        var newAccount = new Account
        {
            Id = Guid.NewGuid(),
        };
        var contact = new Contact
        {
            AccountId = currentAccount.Id
        };

        // act
        contact.UpdateAccount(newAccount);

        // assert
        contact.AccountId.Should().Be(newAccount.Id);
    }

    [Theory]
    [InlineData(0, "0")]
    [InlineData(100, "100")]
    [InlineData(-100, "-100")]
    public void SetUserId_ShouldSet_Correct(int input, string expected)
    {
        // arrange
        var contact = new Contact();

        // act
        contact.SetUserId(input);

        // assert
        Assert.Equal(expected, contact.BtcBitrixId);
    }
}
