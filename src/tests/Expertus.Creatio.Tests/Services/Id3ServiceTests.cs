using AutoMapper;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.Mapping;
using Edenlab.Creatio.EventSourcing;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Abstractions.Clients.Id3;
using Expertus.Creatio.Core.Services;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3.Profiles;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using FluentValidation;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using Moq;
using System.Globalization;

namespace Expertus.Creatio.Tests.Services;

public class Id3ServiceTests
{
    private readonly CreatioFixture _fixture = new();
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<IId3Client> _mockClient = new();
    private readonly Mock<IEventStore> _mockEventStore = new();
    private readonly Mock<ILocalizationStorage> _mockLocalizationStorage = new();
    private readonly Mock<ISysSettingsService> _mockSysSettingsService = new();
    private readonly Mock<ILogger<Id3Service>> _mockLogger = new();
    private readonly Id3Service _sut;
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly Mock<IDistributedCache> _mockDistributedCache = new();
    private readonly Mock<IValidator<Id3UpdateUserCareerRequest>> _mockUserCareerRequestValidator = new();

    public Id3ServiceTests()
    {
        _sut = new Id3Service(
            _dbContext,
            _mockClient.Object,
            _mockEventStore.Object,
            _mockLocalizationStorage.Object,
            _mockSysSettingsService.Object,
            _mockLogger.Object,
            _mockDateTimeService.Object,
            _mapper.Object,
            _mockDistributedCache.Object,
            new Mock<IDistributedLock>().Object,
            _mockUserCareerRequestValidator.Object);
    }

    [Fact]
    public async Task PutContactAsync_ShouldThrowException_WhenNotFoundContact()
    {
        var contactId = Guid.NewGuid();

        await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _sut.PutContactAsync(contactId, CancellationToken.None);
        });
        _mockLocalizationStorage.Verify(x => x.Get("id3.validation.contact_not_found", It.IsAny<string>(), It.IsAny<CultureInfo>()), Times.Once);
        _mockLocalizationStorage.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task PutContactAsync_ShouldThrowException_WhenContactIsEmployee()
    {
        var contactId = Guid.NewGuid();
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .With(x => x.TypeId, DbConst.Contacts.Types.Employee)
            .Create();
        _dbContext.Contacts.Add(contact);

        await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _sut.PutContactAsync(contactId, CancellationToken.None);
        });
        _mockLocalizationStorage.Verify(x => x.Get("id3.validation.contact_employee", It.IsAny<string>(), It.IsAny<CultureInfo>()), Times.Once);
        _mockLocalizationStorage.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task PutContactAsync_ShouldCorrectMap_ContactToRequest(bool isEmptyBirthday)
    {
        var contactId = Guid.NewGuid();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .With(x => x.BirthDate, isEmptyBirthday ? null : DateTimeOffset.Now.DateTime)
            .Create();
        _dbContext.Contacts.Add(contact);
        _mockClient.Setup(x => x.PutProfileAsync(It.IsAny<Id3PutProfileRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Id3PutProfileResponse());

        await _sut.PutContactAsync(contactId, CancellationToken.None);

        _mockClient.Verify(x => x.PutProfileAsync(
            It.Is<Id3PutProfileRequest>(r =>
                r.UserId == contact.BtcBitrixId &&
                r.Email == contact.Email &&
                r.FirstName == contact.GivenName &&
                r.MiddleName == contact.MiddleName &&
                r.LastName == contact.Surname &&
                r.Phone == contact.MobilePhone &&
                r.Company == contact.Account!.Name &&
                r.Birthday == (isEmptyBirthday ?
                    string.Empty
                    : TimeZoneInfo.ConvertTimeFromUtc(contact.BirthDate!.Value, timeZone)
                        .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)) &&
                r.UpdateDate == TimeZoneInfo.ConvertTimeFromUtc(contact.ModifiedOn!.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) &&
                r.JobTitle == contact.Job!.Name &&
                r.JobCode == contact.Job!.BtcJobId3),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PutContactAsync_ShouldThrowException_WhenResponseStatusEqualsOne()
    {
        var contactId = Guid.NewGuid();
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .Create();
        _dbContext.Contacts.Add(contact);
        _mockClient.Setup(x => x.PutProfileAsync(It.IsAny<Id3PutProfileRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Id3PutProfileResponse { Status = 1 });

        await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _sut.PutContactAsync(contactId, CancellationToken.None);
        });
    }

    [Fact]
    public async Task PutContactAsync_ShouldThrowException_WhenClientThrowException()
    {
        var contactId = Guid.NewGuid();
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .Create();
        _dbContext.Contacts.Add(contact);
        var exception = new Exception();
        _mockClient.Setup(x => x.PutProfileAsync(It.IsAny<Id3PutProfileRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        await Assert.ThrowsAsync<Exception>(async () =>
        {
            await _sut.PutContactAsync(contactId, CancellationToken.None);
        });
    }

    [Fact]
    public async Task UpdateContactAsync_ShouldThrowException_WhenNotFoundContact()
    {
        var contactId = Guid.NewGuid();

        await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _sut.UpdateContactAsync(contactId, CancellationToken.None);
        });
        _mockLocalizationStorage.Verify(x => x.Get("id3.validation.contact_not_found", It.IsAny<string>(), It.IsAny<CultureInfo>()), Times.Once);
        _mockLocalizationStorage.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateContactAsync_ShouldCorrectMap_ContactToRequest(bool isEmptyBirthday)
    {
        var contactId = Guid.NewGuid();
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .With(x => x.BirthDate, isEmptyBirthday ? null : DateTimeOffset.Now.DateTime)
            .Create();
        _dbContext.Contacts.Add(contact);
        _mockClient.Setup(x => x.UpdateProfileAsync(It.IsAny<Id3UpdateProfileRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Id3UpdateProfileResponse());

        await _sut.UpdateContactAsync(contactId, CancellationToken.None);

        _mockClient.Verify(x => x.UpdateProfileAsync(
            It.Is<Id3UpdateProfileRequest>(r =>
                r.UserId == contact.BtcBitrixId &&
                r.FirstName == contact.GivenName &&
                r.MiddleName == contact.MiddleName &&
                r.LastName == contact.Surname &&
                r.Phone == contact.MobilePhone &&
                r.Company == contact.Account!.Name &&
                r.Birthday == (isEmptyBirthday ?
                    string.Empty
                    : TimeZoneInfo.ConvertTimeFromUtc(contact.BirthDate!.Value, timeZone)
                        .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture)) &&
                r.UpdateDate == TimeZoneInfo.ConvertTimeFromUtc(contact.ModifiedOn!.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) &&
                r.JobTitle == contact.Job!.Name &&
                r.ContactId == contact.Id.ToString() &&
                r.JobCode == contact.Job!.BtcJobId3),
            It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateContactAsync_ShouldThrowException_WhenResponseStatusEqualsOne()
    {
        var contactId = Guid.NewGuid();
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .Create();
        _dbContext.Contacts.Add(contact);
        _mockClient.Setup(x => x.UpdateProfileAsync(It.IsAny<Id3UpdateProfileRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Id3UpdateProfileResponse { Status = 1 });

        await Assert.ThrowsAsync<BusinessException>(async () =>
        {
            await _sut.UpdateContactAsync(contactId, CancellationToken.None);
        });
    }

    [Fact]
    public async Task UpdateContactAsync_ShouldThrowException_WhenClientThrowException()
    {
        var contactId = Guid.NewGuid();
        var contact = _fixture
            .Build<Contact>()
            .With(x => x.Id, contactId)
            .Create();
        _dbContext.Contacts.Add(contact);
        var exception = new Exception();
        _mockClient.Setup(x => x.UpdateProfileAsync(It.IsAny<Id3UpdateProfileRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(exception);

        await Assert.ThrowsAsync<Exception>(async () =>
        {
            await _sut.UpdateContactAsync(contactId, CancellationToken.None);
        });
    }
}
