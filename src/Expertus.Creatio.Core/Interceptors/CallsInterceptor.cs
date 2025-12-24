using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Core.Features.Contacts.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public sealed class CallsInterceptor : BaseEntityInterceptor<Call>
{
    private readonly IMediator _mediator;

    public CallsInterceptor(
        IMediator mediator)
    {
        _mediator = mediator;
    }

    public override async ValueTask BeforeInsertAsync(Call entity)
    {
        await UpdateCreatedOnAsync(entity);
    }

    public override async ValueTask BeforeUpdateAsync(
        Call entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Call.CalledId)))
        {
            await UpdateCreatedOnAsync(entity);
        }
    }

    public async Task UpdateCreatedOnAsync(Call entity)
    {
        if (entity.DirectionId != DbConst.Calls.Directions.Incoming ||
            string.IsNullOrEmpty(entity.CalledId))
        {
            return;
        }

        var contactId = await _mediator.Send(new GetContactByPhoneNumberQuery(entity.CalledId!));
        if (contactId is null)
        {
            return;
        }

        entity.CreatedById = contactId;
    }
}
