using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.ContactDirections.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;

public class SubscribeContactByUcdTypeHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext;
    private readonly SubscribeContactByUcdTypeHandler _sut;
    private readonly CreatioFixture _fixture;

    public SubscribeContactByUcdTypeHandlerTests()
    {
        _dbContext = new ExpertusTestDbContext();
        _sut = new SubscribeContactByUcdTypeHandler(_dbContext);
        _fixture = new CreatioFixture();
    }
    
    [Fact]
    public async Task Handle_ShouldAdd_Subscribed_ContactDirections()
    {
        var contactId = Guid.NewGuid();
        var ucdTypeId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByUcdTypeCommand(contactId,ucdTypeId,productId);
        
        var ucdType = _fixture.Build<BtcUcdType>()
            .With(x => x.Id, ucdTypeId)
            .With(x => x.IsSubscribedToEmailNewsletter, true)
            .Create();

        
         var mainProduct = _fixture.Build<Product>()
             .With(x => x.BtcGoodsId, directionId)
             .Create();
        
        var product = _fixture.Build<Product>()
            .With(x => x.Id, productId)
            .With(x => x.BtcMainProduct2, mainProduct)
            .Create();

        _dbContext.UcdTypes.Add(ucdType);
        _dbContext.Products.Add(product);
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();
        
        await _sut.Handle(command, CancellationToken.None);
        
        (await _dbContext.ContactDirections.CountAsync()).Should().Be(contactDirectionsOnStartCount + 1);
        (await _dbContext.ContactDirections.AnyAsync(x => x.DirectionId == directionId &&
                x.ContactId == contactId && 
                x.IsSubscribedToEmailNewsletter &&
                x.SubscriptionStatusSourceId == DbConst.SubscriptionStatusSources.BusinessProcess)
            ).Should().Be(true);
    }
    
    [Fact]
    public async Task Handle_ShouldIgnore_Adding_If_ContactDirection_Already_Exist()
    {
        var contactId = Guid.NewGuid();
        var ucdTypeId = Guid.NewGuid();
        var productId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByUcdTypeCommand(contactId,ucdTypeId,productId);
        
        var ucdType = _fixture.Build<BtcUcdType>()
            .With(x => x.Id, ucdTypeId)
            .With(x => x.IsSubscribedToEmailNewsletter, true)
            .Create();

        
        var mainProduct = _fixture.Build<Product>()
            .With(x => x.BtcGoodsId, directionId)
            .Create();
        
        var product = _fixture.Build<Product>()
            .With(x => x.Id, productId)
            .With(x => x.BtcMainProduct2, mainProduct)
            .Create();
        
        var contactDirection = _fixture.Build<EdlDirectionInContact>()
            .With(x => x.ContactId, contactId)
            .With(x => x.DirectionId, directionId)
            .Create();
        
        _dbContext.UcdTypes.Add(ucdType);
        _dbContext.Products.Add(product);
        _dbContext.ContactDirections.Add(contactDirection);
        var contactDirectionsOnStartCount = _dbContext.ContactDirections.Count();
        
        await _sut.Handle(command, CancellationToken.None);
        
        (await _dbContext.ContactDirections.CountAsync()).Should().Be(contactDirectionsOnStartCount);
        (await _dbContext.ContactDirections.AnyAsync(x => x.DirectionId == directionId &&
            x.ContactId == contactId)).Should().Be(true);
    }
}
