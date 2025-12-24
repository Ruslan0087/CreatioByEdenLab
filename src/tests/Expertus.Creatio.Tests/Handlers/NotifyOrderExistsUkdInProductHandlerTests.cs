using Edenlab.Creatio.Abstractions.Identities;
using Edenlab.Creatio.Abstractions.Models;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Identities.Models;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Core.Features.Orders.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;
using System.Globalization;

namespace Expertus.Creatio.Tests.Handlers;

public class NotifyOrderExistsUkdInProductHandlerTests
{
    private readonly NotifyOrderExistsUkdInProductHandler _sut;
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<INotificationService> _mockNotificationService = new();
    private readonly Mock<IEntitySchemaManager> _mockEntitySchemaManager = new();
    private readonly Mock<ILocalizationStorage> _mockLocalizationStorage = new();
    private readonly Mock<ILiveUpdatesService> _mockLiveUpdatesService = new();
    private readonly Mock<IUserManager> _mockUserManager = new();

    public NotifyOrderExistsUkdInProductHandlerTests()
    {
        _sut = new NotifyOrderExistsUkdInProductHandler(
            _dbContext,
            _mockNotificationService.Object,
            _mockEntitySchemaManager.Object,
            _mockLocalizationStorage.Object,
            _mockLiveUpdatesService.Object,
            _mockUserManager.Object);
    }

    [Fact]
    public async Task Handle_ShouldNot_NotifyIfNotExists_UkdInProduct()
    {
        //arrange
        var orderId = Guid.NewGuid();
        _dbContext.Setup(new OrderProduct
        {
            OrderId = orderId,
            BtcUKDWithLinkId = null
        });
        var command = new NotifyOrderExistsUkdInProductCommand(orderId, Guid.NewGuid());

        //act
        await _sut.Handle(command, CancellationToken.None);

        //assert
        _mockNotificationService.Verify(x => x.Push(It.IsAny<Notification>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_NotifyIfExists_UkdInProduct()
    {
        //arrange
        var orderId = Guid.NewGuid();
        var orderSchemaUId = Guid.NewGuid();
        var contactId = Guid.NewGuid();
        const string notificationMessage = "TestMessage";
        _dbContext.Setup(new OrderProduct
        {
            OrderId = orderId,
            BtcUKDWithLinkId = Guid.NewGuid()
        });
        var mockOrderSchema = new Mock<IEntitySchema>();
        mockOrderSchema.Setup(x => x.UId).Returns(orderSchemaUId);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaByName("Order")).Returns(mockOrderSchema.Object);
        _mockLocalizationStorage.Setup(x => x.Get("notifications.orders.exists_ukd_in_product", null, CultureInfo.InvariantCulture))
            .Returns(notificationMessage);
        _mockUserManager.Setup(x => x.GetByContactIdAsync(contactId, CancellationToken.None)).ReturnsAsync(new User
        {
            Culture = CultureInfo.InvariantCulture
        });
        var command = new NotifyOrderExistsUkdInProductCommand(orderId, contactId);

        //act
        await _sut.Handle(command, CancellationToken.None);

        //assert
        _mockNotificationService.Verify(
            x => x.Push(It.Is<Notification>(
                y => y.ReceiverContactId == contactId &&
                    y.NotificationTypeId == DbConst.Notification.Type.Notification &&
                    y.Title == notificationMessage &&
                    y.EntitySchemaUId == orderSchemaUId)),
            Times.Once);
    }

    [Fact]
    public async Task Handle_Should_SendMessage_ByWebSocket()
    {
        //arrange
        var userId = Guid.NewGuid();
        var orderId = Guid.NewGuid();
        var orderSchemaUId = Guid.NewGuid();
        var contactId = Guid.NewGuid();
        var sysCultureId = Guid.NewGuid();
        const string notificationMessage = "TestMessage";
        _dbContext.Setup(new OrderProduct
        {
            OrderId = orderId,
            BtcUKDWithLinkId = Guid.NewGuid()
        });
        var mockOrderSchema = new Mock<IEntitySchema>();
        mockOrderSchema.Setup(x => x.UId).Returns(orderSchemaUId);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaByName("Order")).Returns(mockOrderSchema.Object);
        _mockLocalizationStorage.Setup(x => x.Get("notifications.orders.exists_ukd_in_product", null, CultureInfo.InvariantCulture))
            .Returns(notificationMessage);
        _mockUserManager.Setup(x => x.GetByContactIdAsync(contactId, CancellationToken.None)).ReturnsAsync(new User
        {
            Id = userId,
            SysCultureId = sysCultureId
        });
        _dbContext.Setup(new SysCulture
        {
            Id = sysCultureId,
            Name = CultureInfo.InvariantCulture.Name
        });
        var command = new NotifyOrderExistsUkdInProductCommand(orderId, contactId);

        //act
        await _sut.Handle(command, CancellationToken.None);

        //assert
        _mockLiveUpdatesService.Verify(
            x => x.Send(userId, "BtcUniversalNotifications", It.IsAny<object>(), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
