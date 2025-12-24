using AutoMapper;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Core.Features.EmailCampaigns.Dto;
using Expertus.Creatio.Core.Services;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Esputnik;
using Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;
using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.FeatureManagement;
using Moq;

namespace Expertus.Creatio.Tests.Services;

public class EsputnikServiceTests
{
    private readonly CreatioFixture _fixture = new();
    private readonly ExpertusTestDbContext _dbContext;
    private readonly Mock<IEsputnikClient> _esputnikClient;
    private readonly Mock<IFeatureManager> _featuresService;
    private readonly Mock<IMediator> _mediator;
    private readonly Mock<IMapper> _mapper;
    private readonly Mock<IDateTimeService> _dateTimeService;
    private readonly EsputnikService _sut;

    public EsputnikServiceTests()
    {
        _dbContext = new ExpertusTestDbContext();
        Mock<IUserContext> userContext = new();
        _esputnikClient = new Mock<IEsputnikClient>();
        _featuresService = new Mock<IFeatureManager>();
        Mock<ILiveUpdatesService> liveUpdatesService = new();
        Mock<ISysSettingsService> sysSettingsService = new();
        Mock<IHashingService> hashingService = new();
        Mock<IDistributedCache> distributedCache = new();
        _mediator = new Mock<IMediator>();
        _mapper = new Mock<IMapper>();
        _dateTimeService = new Mock<IDateTimeService>();
        _sut = new EsputnikService(
            _dbContext,
            userContext.Object,
            _esputnikClient.Object,
            _featuresService.Object,
            sysSettingsService.Object,
            hashingService.Object,
            liveUpdatesService.Object,
            new NullLogger<EsputnikService>(),
            distributedCache.Object,
            new Mock<IDistributedLock>().Object,
            _mediator.Object,
            _mapper.Object,
            _dateTimeService.Object);
    }

    #region UpdateEmailCampaignNameAsync

    [Fact]
    public async Task UpdateEmailCampaignNameAsync_ShouldSkip_EsputnikSend_IfFeature_Disabled()
    {
        // arrange
        _featuresService.Setup(x => x.IsEnabledAsync(Features.EnableEsputnikIntegration)).ReturnsAsync(false);

        // act
        await _sut.UpdateEmailCampaignNameAsync(Guid.Empty);

        // assert
        _esputnikClient.Verify(x => x.GetEmailTemplateAsync(
            It.IsAny<Guid>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEmailCampaignNameAsync_ShouldSkip_EsputnikSend_EmailCampaign_HasNo_EsputnikAccountId()
    {
        // arrange
        _featuresService.Setup(x => x.IsEnabledAsync(Features.EnableEsputnikIntegration)).ReturnsAsync(true);
        var emailCampaign = _fixture
            .Build<EdlEmailCampaign>()
            .Without(x => x.EsputnikAccount)
            .Without(x => x.EsputnikAccountId)
            .Create();
        _dbContext.EmailCampaigns.Add(emailCampaign);

        // act
        await _sut.UpdateEmailCampaignNameAsync(emailCampaign.Id);

        // assert
        _esputnikClient.Verify(x => x.GetEmailTemplateAsync(
            It.IsAny<Guid>(),
            It.IsAny<string>(),
            It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateEmailCampaignNameAsync_ShouldSet_StatusDraft_IfTemplate_NotFound()
    {
        // arrange
        _featuresService.Setup(x => x.IsEnabledAsync(Features.EnableEsputnikIntegration)).ReturnsAsync(true);
        var emailCampaign = _fixture
            .Build<EdlEmailCampaign>()
            .With(x => x.StatusId, DbConst.EmailCampaigns.Statuses.Scheduled)
            .Create();
        _dbContext.EmailCampaigns.Add(emailCampaign);

        _esputnikClient.Setup(x => x.GetEmailTemplateAsync(
            emailCampaign.EsputnikAccountId!.Value,
            emailCampaign.EsputnikTemplate!,
            It.IsAny<CancellationToken>())).ReturnsAsync(new EsputnikEmailTemplateResponse());

        // act
        await _sut.UpdateEmailCampaignNameAsync(emailCampaign.Id);

        // assert
        emailCampaign.StatusId.Should().Be(DbConst.EmailCampaigns.Statuses.Draft);
    }

    [Fact]
    public async Task UpdateEmailCampaignNameAsync_ShouldSet_Name_OfEsputnik_TemplateName()
    {
        // arrange
        _featuresService.Setup(x => x.IsEnabledAsync(Features.EnableEsputnikIntegration)).ReturnsAsync(true);
        var emailCampaign = _fixture
            .Build<EdlEmailCampaign>()
            .Create();
        _dbContext.EmailCampaigns.Add(emailCampaign);

        _esputnikClient.Setup(x => x.GetEmailTemplateAsync(
            emailCampaign.EsputnikAccountId!.Value,
            It.IsAny<string>(),
            It.IsAny<CancellationToken>())).ReturnsAsync(new EsputnikEmailTemplateResponse
        {
            Name = "test"
        });

        // act
        await _sut.UpdateEmailCampaignNameAsync(emailCampaign.Id);

        // assert
        emailCampaign.Name.Should().Be("test");
    }

    #endregion

    #region ProcessContactActivitiesAsync

    [Fact]
    public async Task ProcessContactActivitiesAsync_ShouldProcess_AllEsputnikAccounts()
    {
        //arrange
        var esputnikAccounts = new EdlEsputnikAccount[]
        {
            new() { Id = Guid.NewGuid(), RecordInactive = false },
            new() { Id = Guid.NewGuid(), RecordInactive = false },
            new() { Id = Guid.NewGuid(), RecordInactive = true }
        };
        _dbContext.Setup(esputnikAccounts);

        _dateTimeService.Setup(x => x.UtcNow).Returns(new DateTime(2024, 4, 10, 12, 0, 0, DateTimeKind.Utc));
        _esputnikClient.Setup(x => x.GetContactActivitiesAsync(
                It.IsAny<Guid>(),
                It.IsAny<EsputnikGetContactActivitiesRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<EsputnikGetContactActivity>());

        //act
        await _sut.ProcessContactActivitiesAsync();

        //assert
        foreach (var esputnikAccount in esputnikAccounts)
        {
            _esputnikClient.Verify(
                x => x.GetContactActivitiesAsync(
                    esputnikAccount.Id,
                    It.IsAny<EsputnikGetContactActivitiesRequest>(),
                    It.IsAny<CancellationToken>()),
                esputnikAccount.RecordInactive ? Times.Never : Times.Once);
        }
    }

    [Fact]
    public async Task ProcessContactActivitiesAsync_ShouldExecute_WhileNotReturn_EmptyCollection()
    {
        //arrange
        var esputnikAccount = new EdlEsputnikAccount { Id = Guid.NewGuid() };
        _dbContext.Setup(esputnikAccount);
        _dateTimeService.Setup(x => x.UtcNow).Returns(new DateTime(2024, 4, 10, 12, 0, 0, DateTimeKind.Utc));

        const int maxIteration = 5;
        var iteration = 0;
        _esputnikClient.Setup(x => x.GetContactActivitiesAsync(
                It.IsAny<Guid>(),
                It.IsAny<EsputnikGetContactActivitiesRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                if (iteration >= maxIteration)
                {
                    return Array.Empty<EsputnikGetContactActivity>();
                }
                iteration++;
                return new List<EsputnikGetContactActivity> { new() { Id = Guid.NewGuid() } };
            });

        //act
        await _sut.ProcessContactActivitiesAsync();

        //assert
        _esputnikClient.Verify(x => x.GetContactActivitiesAsync(esputnikAccount.Id,
                It.IsAny<EsputnikGetContactActivitiesRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Exactly(maxIteration + 1));
    }

    [Fact]
    public async Task ProcessContactActivitiesAsync_ShouldUpdate_EmailCampaignAudience()
    {
        //arrange
        var esputnikAccount = new EdlEsputnikAccount { Id = Guid.NewGuid() };
        _dbContext.Setup(esputnikAccount);
        _dateTimeService.Setup(x => x.UtcNow).Returns(new DateTime(2024, 4, 10, 12, 0, 0, DateTimeKind.Utc));

        var contactActivities = new List<EsputnikGetContactActivity>
        {
            new()
            {
                MediaType = EsputnikConstants.MediaTypes.Email
            }
        };
        var command = new UpdateEmailCampaignAudienceCommand(Array.Empty<EmailCampaignAudienceItem>());
        _mapper.Setup(x =>
                x.Map<UpdateEmailCampaignAudienceCommand>(
                    It.Is<List<EsputnikGetContactActivity>>(y => y.Contains(contactActivities[0]))))
            .Returns(command);

        var isExecuted = false;
        _esputnikClient.Setup(x => x.GetContactActivitiesAsync(
                It.IsAny<Guid>(),
                It.IsAny<EsputnikGetContactActivitiesRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                if (isExecuted)
                {
                    return Array.Empty<EsputnikGetContactActivity>();
                }
                isExecuted = true;
                return contactActivities;
            });

        //act
        await _sut.ProcessContactActivitiesAsync();

        //assert
        _mediator.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ProcessContactActivitiesAsync_ShouldUnsubscribe_ContactDirection()
    {
        //arrange
        var esputnikAccount = new EdlEsputnikAccount { Id = Guid.NewGuid() };
        _dbContext.Setup(esputnikAccount);
        _dateTimeService.Setup(x => x.UtcNow).Returns(new DateTime(2024, 4, 10, 12, 0, 0, DateTimeKind.Utc));

        var contactActivities = new List<EsputnikGetContactActivity>
        {
            new()
            {
                MediaType = EsputnikConstants.MediaTypes.Email,
                Status = EsputnikConstants.ActivityStatuses.Unsubscribed
            }
        };
        var command = new UnsubscribeContactDirectionCommand(Array.Empty<UnsubscribeContactDirectionItem>());
        _mapper.Setup(x =>
                x.Map<UnsubscribeContactDirectionCommand>(
                    It.Is<IEnumerable<EsputnikGetContactActivity>>(y => y.Contains(contactActivities[0]))))
            .Returns(command);

        var isExecuted = false;
        _esputnikClient.Setup(x => x.GetContactActivitiesAsync(
                It.IsAny<Guid>(),
                It.IsAny<EsputnikGetContactActivitiesRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(() =>
            {
                if (isExecuted)
                {
                    return Array.Empty<EsputnikGetContactActivity>();
                }
                isExecuted = true;
                return contactActivities;
            });

        //act
        await _sut.ProcessContactActivitiesAsync();

        //assert
        _mediator.Verify(x => x.Send(command, It.IsAny<CancellationToken>()), Times.Once);
    }

    #endregion
}
