using Expertus.Creatio.Core.Features.Id3.Users.Models;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class Id3UserTests
{
    private readonly Fixture _fixture = new Fixture();

    [Fact]
    public void CreateContact_ShouldSkip_JobColumns_IfJob_IsNull()
    {
        // arrange
        var id3User = new Id3User();

        // act
        var contact = id3User.CreateContact(null, null);

        // assert
        contact.Job.Should().BeNull();
        contact.JobTitle.Should().BeNull();
        contact.BtcJobId3.Should().BeNull();
    }

    [Fact]
    public void CreateContact_ShouldSkip_AccountColumns_IfAccount_IsNull()
    {
        // arrange
        var id3User = new Id3User();

        // act
        var contact = id3User.CreateContact(null, null);

        // assert
        contact.Account.Should().BeNull();
    }

    [Fact]
    public void CreateContact_ShouldSet_ColumnValues()
    {
        // arrange
        var job = new Job
        {
            Id = Guid.NewGuid(),
            Name = "test job",
            BtcJobId3 = "112233"
        };
        var account = new Account { Name = "test account" };
        var id3User = _fixture.Create<Id3User>();

        // act
        var contact = id3User.CreateContact(account, job);

        // assert
        contact.Id.Should().Be(id3User.Id);
        contact.Email.Should().Be(id3User.Email);
        contact.BtcEmailVerification.Should().Be(id3User.Email);
        contact.Surname.Should().Be(id3User.LastName);
        contact.GivenName.Should().Be(id3User.FirstName);
        contact.MiddleName.Should().Be(id3User.MiddleName);
        contact.BirthDate.Should().Be(id3User.BirthDate);
        contact.MobilePhone.Should().Be(id3User.MobilePhone);
        contact.BtcCreatedInID3.Should().BeTrue();
        contact.Account.Should().Be(account);
        contact.Job.Should().Be(job);
        contact.JobTitle.Should().Be(job.Name);
        contact.BtcJobId3.Should().Be(job.BtcJobId3);
    }
}
