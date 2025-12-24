using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.ContactDirections.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;

public class SubscribeContactByOrderProductHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext;
    private readonly SubscribeContactByOrderProductHandler _sut;
    private readonly CreatioFixture _fixture;


    public SubscribeContactByOrderProductHandlerTests()
    {
        _dbContext = new ExpertusTestDbContext();
        _sut = new SubscribeContactByOrderProductHandler(_dbContext);
        _fixture = new CreatioFixture();
    }
    
    [Fact]
    public async Task Handle_Should_Subscribe_Contact_By_Order_Product()
    {
        var contactId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByOrderProductCommand(contactId,productId);
        
        var product = _fixture.Build<Product>()
            .With(x => x.Id, productId)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcGoodsId, directionId)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);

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
    public async Task Handle_Should_Not_Subscribe_Contact_If_Direction_Not_Found()
    {
        var contactId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var command = new SubscribeContactByOrderProductCommand(contactId,productId);
        var product = _fixture.Build<Product>()
            .With(x => x.Id, productId)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .Without(z => z.BtcGoods)
                    .Without(z => z.BtcGoodsId)
                    .Create())
                .Create())
            .Create();
        _dbContext.Setup(product);
        
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();
        
        await _sut.Handle(command, CancellationToken.None);
        
        _dbContext.ContactDirections.Count().Should().Be(contactDirectionsOnStartCount);
    }
    
    [Fact]
    public async Task Handle_Should_Not_Subscribe_Contact_If_Already_Subscribed()
    {
        var contactId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByOrderProductCommand(contactId,productId);
        
        var product = _fixture.Build<Product>()
            .With(x => x.Id, productId)
            .Do(x => x.BtcLeadProduct = _fixture.Build<Product>()
                .Do(u => u.BtcMainProduct2 = _fixture.Build<Product>()
                    .With(y => y.BtcGoodsId, directionId)
                    .Create())
                .Create())
            .Create();
        var contactDirection = _fixture.Build<EdlDirectionInContact>()
            .With(x => x.ContactId, contactId)
            .With(x => x.DirectionId, directionId)
            .Create();


        _dbContext.Setup(contactDirection);
        _dbContext.Setup(product);
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();
        
        await _sut.Handle(command, CancellationToken.None);
        
        _dbContext.ContactDirections.Count().Should().Be(contactDirectionsOnStartCount);
    }

}

