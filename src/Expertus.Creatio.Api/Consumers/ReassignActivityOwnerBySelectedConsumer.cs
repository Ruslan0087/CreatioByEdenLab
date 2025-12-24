using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Models;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Compability;
using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Data;
using MassTransit;
using Microsoft.Extensions.Logging;
using System;

namespace Expertus.Creatio.Api.Consumers;

public class ReassignActivityOwnerBySelectedConsumer : IConsumer<ReassignActivityOwnerBySelectedMessage>
{
    private readonly IActivityHelper _activityHelper;
    private readonly INotificationService _notificationService;
    private readonly IEntitySchemaManager _entitySchemaManager;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly IUserContext _userContext;
    private readonly ILogger<ReassignActivityOwnerBySelectedConsumer> _logger;

    public ReassignActivityOwnerBySelectedConsumer(
        IActivityHelper activityHelper,
        INotificationService notificationService,
        IEntitySchemaManager entitySchemaManager,
        ILocalizationStorage localizationStorage,
        IUserContext userContext,
        ILogger<ReassignActivityOwnerBySelectedConsumer> logger)
    {
        _activityHelper = activityHelper;
        _notificationService = notificationService;
        _entitySchemaManager = entitySchemaManager;
        _localizationStorage = localizationStorage;
        _userContext = userContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<ReassignActivityOwnerBySelectedMessage> context)
    {
        try
        {
            _activityHelper.ChangeOwnerInActivitiesBySelect(
                context.Message.SelectedIds,
                context.Message.NewOwnerId,
                context.Message.NewDate);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while reassigning activities owner with request: {@Request}",
                context.Message);

            var notification = new Notification(
                _entitySchemaManager.GetSchemaByName("Contact").UId,
                _userContext.CurrentUser.ContactId!.Value,
                _localizationStorage.Get("notifications.activities.failed_to_reassign_owner"))
            {
                SubjectId = context.Message.NewOwnerId,
                NotificationTypeId = DbConst.Notification.Type.Notification
            };
            await _notificationService.Push(notification);
        }
    }
}
