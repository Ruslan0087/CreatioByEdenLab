using Edenlab.Creatio.Abstractions.Identities.Permissions;
using Expertus.Creatio.Contracts.Messages.Events.Activities;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events.Activities;

public class ActivityCreatedConsumer : IConsumer<ActivityCreated>
{
    private readonly IPermissionsManager _permissionsManager;

    public ActivityCreatedConsumer(IPermissionsManager permissionsManager)
    {
        _permissionsManager = permissionsManager;
    }

    public async Task Consume(ConsumeContext<ActivityCreated> context)
    {
        await _permissionsManager.GrantRecordRightsAsync(
            new RecordRights<Activity>(context.Message.Id, RightOperation.ReadWithDelegation)
            {
                SysAdminUnitId = DbConst.SysAdminUnit.ActivityReadEditRights
            });
        await _permissionsManager.GrantRecordRightsAsync(
            new RecordRights<Activity>(context.Message.Id, RightOperation.ReadWithDelegation)
            {
                SysAdminUnitId = DbConst.SysAdminUnit.ActivityReadRights
            });
    }
}
