using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Expertus.Creatio.Abstractions.Persistence;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Interceptors;

public class ManagersSupportGroupsInterceptor : BaseEntityInterceptor<BtcManagersSupportGroups>
{
    private readonly IValidator<BtcManagersSupportGroups> _validator;
    private readonly IDbContext _dbContext;

    public ManagersSupportGroupsInterceptor(
        IValidator<BtcManagersSupportGroups> validator,
        IDbContext dbContext)
    {
        _validator = validator;
        _dbContext = dbContext;
    }

    public override async ValueTask BeforeInsertAsync(BtcManagersSupportGroups entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }

    public override async ValueTask AfterInsertAsync(BtcManagersSupportGroups entity)
    {
        await SetContactSupportGroupAsync(entity);
    }

    public override async ValueTask AfterUpdateAsync(
        BtcManagersSupportGroups entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name is "BtcBtcSupportGroupsContactId" or "BtcContactId"))
        {
            await SetContactSupportGroupAsync(entity);
        }
    }

    private async Task SetContactSupportGroupAsync(BtcManagersSupportGroups entity)
    {
        var contact = await _dbContext.Contacts.FindAsync(entity.BtcContactId!.Value);
        if (contact is not null)
        {
            contact.BtcSupportGroupId = entity.BtcBtcSupportGroupsContactId;
            await _dbContext.SaveChangesAsync();
        }
    }
}
