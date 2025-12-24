using Edenlab.Creatio.Abstractions.Identities;
using Edenlab.Creatio.Abstractions.Identities.Permissions;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Activities.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ActivitiesInterceptor : BaseEntityInterceptor<Activity>
{
    private readonly IDbContext _dbContext;
    private readonly IPermissionsManager _permissionsManager;
    private readonly IMediator _mediator;
    private readonly IUserManager _userManager;
    private readonly IEventPublisher _eventPublisher;

    public ActivitiesInterceptor(
        IDbContext dbContext,
        IPermissionsManager permissionsManager,
        IMediator mediator,
        IUserManager userManager,
        IEventPublisher eventPublisher)
    {
        _dbContext = dbContext;
        _permissionsManager = permissionsManager;
        _mediator = mediator;
        _userManager = userManager;
        _eventPublisher = eventPublisher;
    }

    public override async ValueTask BeforeSaveAsync(Activity entity)
    {
        await SetCampaignTextAsync(entity);
    }

    public override async ValueTask BeforeInsertAsync(Activity entity)
    {
        await SetCampaignTextAsync(entity);
    }

    public override async ValueTask BeforeUpdateAsync(
        Activity entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == "BtcMcferCampaignId"))
        {
            await SetCampaignTextAsync(entity);
        }
    }

    public override async ValueTask AfterInsertAsync(Activity entity)
    {
        await _eventPublisher.ActivityCreated(entity);
    }

    public override async ValueTask AfterUpdateAsync(
        Activity entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await ClearSalesDepartmentSellerCurrentActivityAsync(entity, changedProperties);
        if (changedProperties.Any(x => x.Property.Name is nameof(Activity.BtcResultTypeId) or nameof(Activity.BtcCallResultId)))
        {
            await RevokeOwnerCallActivityRightsAsync(entity);
        }
    }

    private async Task SetCampaignTextAsync(Activity activity)
    {
        var name = await _dbContext.McferCampaigns
            .Where(x => x.Id == activity.BtcMcferCampaignId)
            .Select(x => x.BtcName)
            .FirstOrDefaultAsync();
        activity.BtcCampaniaText = name;
    }

    private async Task ClearSalesDepartmentSellerCurrentActivityAsync(
        Activity activity,
        IEnumerable<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Activity.StatusId)) &&
            activity.StatusId.In(DbConst.Activities.Status.Completed, DbConst.Activities.Status.Canceled))
        {
            await _mediator.Send(new ClearSalesDepartmentSellerCurrentActivityCommand(activity.Id));
        }
    }

    private async Task RevokeOwnerCallActivityRightsAsync(Activity activity)
    {
        if (!activity.ActivityCategoryId.In(DbConst.Activities.Categories.Call, DbConst.Activities.Categories.CallTask) ||
            activity.OwnerId is null)
        {
            return;
        }

        var user = await _userManager.GetByContactIdAsync(activity.OwnerId.Value);
        if (activity.ActivityCategoryId == DbConst.Activities.Categories.Call)
        {
            await _permissionsManager.RevokeRecordRights(
                new RecordRights<Activity>(activity.Id, RightOperation.All)
                {
                    SysAdminUnitId = user.Id
                });
        }
        else if (activity.ActivityCategoryId == DbConst.Activities.Categories.CallTask &&
                 activity.BtcResultTypeId is not null &&
                 activity.BtcCallResultId is not null)
        {
            await _permissionsManager.RevokeRecordRights(
                new RecordRights<Activity>(activity.Id, RightOperation.Edit | RightOperation.EditWithDelegation)
                {
                    SysAdminUnitId = user.Id
                });
        }
    }
}
