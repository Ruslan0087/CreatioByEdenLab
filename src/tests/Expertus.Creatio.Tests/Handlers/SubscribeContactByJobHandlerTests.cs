using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.ContactDirections.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class SubscribeContactByJobHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext;
    private readonly SubscribeContactByJobHandler _sut;
    private readonly CreatioFixture _fixture;

    public SubscribeContactByJobHandlerTests()
    {
        _dbContext = new ExpertusTestDbContext();
        _sut = new SubscribeContactByJobHandler(_dbContext);
        _fixture = new CreatioFixture();
    }
    
    [Fact]
    public async Task Handle_ShouldAdd_Subscribed_ContactDirections()
    {
        var contactId = new Guid();
        var jobId = new Guid();
        var directionId = new Guid();
        var command = new SubscribeContactByJobCommand(contactId,jobId);
        
        var jobDirection = _fixture.Build<EdlJobDirection>()
            .With(x => x.JobId, jobId)
            .With(x => x.DirectionId, directionId)
            .Create();
        
        _dbContext.Setup(jobDirection);
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();

        

        await _sut.Handle(command, CancellationToken.None);
        _dbContext.ContactDirections.Count().Should().Be(contactDirectionsOnStartCount + 1);
        _dbContext.ContactDirections.Any(x => x.DirectionId == directionId &&
            x.ContactId == contactId && 
            x.IsSubscribedToEmailNewsletter &&
            x.SubscriptionStatusSourceId == DbConst.SubscriptionStatusSources.BusinessProcess)
            .Should().Be(true);
    }
    
    [Fact]
    public async Task Handle_ShouldIgnore_Adding_If_ContactDirection_Already_Exist()
    {
        var contactId = new Guid();
        var jobId = new Guid();
        var directionId = It.IsAny<Guid>();
        var command = new SubscribeContactByJobCommand(contactId,jobId);
        
        var jobDirection = _fixture.Build<EdlJobDirection>()
            .With(x => x.JobId, jobId)
            .With(x => x.DirectionId, directionId)
            .Create();
        
        var contactDirection = _fixture.Build<EdlDirectionInContact>()
            .With(x => x.ContactId, contactId)
            .With(x => x.DirectionId, directionId)
            .Create();

        _dbContext.Setup(jobDirection);
        _dbContext.Setup(contactDirection);
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();

        await _sut.Handle(command, CancellationToken.None);
        
        _dbContext.ContactDirections.Count().Should().Be(contactDirectionsOnStartCount);
        _dbContext.ContactDirections.Any(x => x.DirectionId == directionId &&
            x.ContactId == contactId).Should().Be(true);
    }
}
