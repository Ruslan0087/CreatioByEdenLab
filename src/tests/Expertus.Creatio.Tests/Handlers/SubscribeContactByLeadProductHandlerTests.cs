using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.ContactDirections.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class SubscribeContactByLeadProductHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext;
    private readonly SubscribeContactByLeadProductHandler _sut;
    private readonly Mock<IProductsRepository> _productsRep;

    public SubscribeContactByLeadProductHandlerTests()
    {
        _productsRep = new Mock<IProductsRepository>();
        _dbContext = new ExpertusTestDbContext();
        _sut = new SubscribeContactByLeadProductHandler(_dbContext, _productsRep.Object);
    }
    
    [Fact]
    public async Task Handle_Should_Not_Subscribe_If_Direction_Not_Found()
    {
        //Arrange
        var contactId = Guid.NewGuid();
        var leadProductId = Guid.NewGuid();
        _productsRep.Setup(x => x.GetProductDirectionIdAsync(It.IsAny<Guid>())).ReturnsAsync((Guid?)null);
        var command = new SubscribeContactByLeadCommand(contactId,leadProductId);

        //Act
        await _sut.Handle(command, CancellationToken.None);

        //Assert
        var contactDirections = await _dbContext.ContactDirections.ToListAsync();
        contactDirections.Should().BeEmpty();
    }
    
    [Fact]
    public async Task Handle_ShouldIgnore_Adding_If_ContactDirection_Already_Exist()
    {
        //Arrange
        var contactId = Guid.NewGuid();
        var leadProductId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByLeadCommand(contactId,leadProductId);
        _productsRep.Setup(x => x.GetProductDirectionIdAsync(It.IsAny<Guid>())).ReturnsAsync(directionId);
        var contactDirection = new EdlDirectionInContact { ContactId = contactId, DirectionId = directionId };
        _dbContext.Setup(contactDirection);

        //Act
        await _sut.Handle(command, CancellationToken.None);

        //Assert
        var contactDirections = await _dbContext.ContactDirections.ToListAsync();
        contactDirections.Should().HaveCount(1)
            .And.OnlyContain(x => ReferenceEquals(x, contactDirection));
    }
    
    [Fact]
    public async Task Handle_Should_Subscribe_Contact_By_Lead_Product()
    {
        //Arrange
        var contactId = Guid.NewGuid();
        var leadProductId = Guid.NewGuid();
        var directionId = Guid.NewGuid();
        var command = new SubscribeContactByLeadCommand(contactId,leadProductId);
        _productsRep.Setup(x => x.GetProductDirectionIdAsync(It.IsAny<Guid>())).ReturnsAsync(directionId);

        //Act
        await _sut.Handle(command, CancellationToken.None);

        //Assert
        var contactDirections = await _dbContext.ContactDirections.ToListAsync();
        contactDirections.Should().HaveCount(1)
            .And.OnlyContain(x => x.DirectionId == directionId &&
                x.ContactId == contactId &&
                x.IsSubscribedToEmailNewsletter &&
                x.SubscriptionStatusSourceId == DbConst.SubscriptionStatusSources.BusinessProcess);
    }
}
