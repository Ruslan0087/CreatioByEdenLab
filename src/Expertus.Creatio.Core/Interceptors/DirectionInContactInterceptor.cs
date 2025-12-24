using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class DirectionInContactInterceptor : BaseEntityInterceptor<EdlDirectionInContact>
{
    private readonly ICreatioBus _creatioBus;

    public DirectionInContactInterceptor(ICreatioBus creatioBus)
    {
        _creatioBus = creatioBus;
    }

    public override async ValueTask AfterUpdateAsync(
        EdlDirectionInContact entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(EdlDirectionInContact.IsSubscribedToEmailNewsletter)) &&
            entity.IsSubscribedToEmailNewsletter &&
            changedProperties.Any(x => x.Property.Name == nameof(EdlDirectionInContact.SubscriptionStatusSourceId) &&
                                       (Guid)x.OldValue! == DbConst.SubscriptionStatusSources.Esputnik) &&
            entity.ContactId is not null &&
            entity.DirectionId is not null)
        {
            await _creatioBus.Publish(new EsputnikRemoveUnsubscribeEmail
            {
                ContactDirectionId = entity.Id
            });
        }
    }
}
