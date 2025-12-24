using Edenlab.Creatio.Abstractions.Identities;
using Edenlab.Creatio.Abstractions.Models;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Orders.Handlers;

public class NotifyOrderExistsUkdInProductHandler : IRequestHandler<NotifyOrderExistsUkdInProductCommand>
{
    private readonly IDbContext _dbContext;
    private readonly INotificationService _notificationService;
    private readonly IEntitySchemaManager _entitySchemaManager;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly ILiveUpdatesService _liveUpdatesService;
    private readonly IUserManager _userManager;

    public NotifyOrderExistsUkdInProductHandler(
        IDbContext dbContext,
        INotificationService notificationService,
        IEntitySchemaManager entitySchemaManager,
        ILocalizationStorage localizationStorage,
        ILiveUpdatesService liveUpdatesService,
        IUserManager userManager)
    {
        _dbContext = dbContext;
        _notificationService = notificationService;
        _entitySchemaManager = entitySchemaManager;
        _localizationStorage = localizationStorage;
        _liveUpdatesService = liveUpdatesService;
        _userManager = userManager;
    }

    public async Task<Unit> Handle(NotifyOrderExistsUkdInProductCommand command, CancellationToken cancellationToken)
    {
        var existsProductWithUkd = await ExistsUkdInProductAsync(command.OrderId, cancellationToken);
        if (!existsProductWithUkd)
        {
            return Unit.Value;
        }

        var user = await _userManager.GetByContactIdAsync(command.ContactId, cancellationToken);
        var message = _localizationStorage.Get("notifications.orders.exists_ukd_in_product", culture: user.Culture);
        await _notificationService.Push(GetNotification(command, message));
        await _liveUpdatesService.Send(user.Id, "BtcUniversalNotifications", new { message, userId = user.Id }, cancellationToken);
        return Unit.Value;
    }

    private async Task<bool> ExistsUkdInProductAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await _dbContext.OrderProducts
            .AnyAsync(
                x => x.OrderId == orderId && x.BtcUKDWithLinkId != null,
                cancellationToken: cancellationToken);
    }

    private Notification GetNotification(NotifyOrderExistsUkdInProductCommand command, string message)
    {
        var schemaUId = _entitySchemaManager.GetSchemaByName("Order").UId;
        return new Notification(schemaUId, command.ContactId, message)
        {
            SubjectId = command.OrderId,
            NotificationTypeId = DbConst.Notification.Type.Notification
        };
    }
}
