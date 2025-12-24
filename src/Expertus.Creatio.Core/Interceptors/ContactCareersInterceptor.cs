using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Contracts.Messages.Id3;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Caching.Distributed;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ContactCareersInterceptor : BaseEntityInterceptor<ContactCareer>
{
    private readonly ICreatioBus _creatioBus;
    private readonly IDistributedCache _distributedCache;

    public ContactCareersInterceptor(
        ICreatioBus creatioBus,
        IDistributedCache distributedCache)
    {
        _creatioBus = creatioBus;
        _distributedCache = distributedCache;
    }

    public override async ValueTask AfterInsertAsync(ContactCareer entity)
    {
        await SendToId3Async(entity);
    }

    public override async ValueTask AfterUpdateAsync(ContactCareer entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name is
            nameof(ContactCareer.AccountId) or
            nameof(ContactCareer.Primary) or
            nameof(ContactCareer.ContactId)) &&
            entity.AccountId is not null)
        {
            await SendToId3Async(entity);
        }
    }

    private async Task SendToId3Async(ContactCareer contactCareer)
    {
        var isFromId3 = await _distributedCache.GetStringAsync($"Id3ContactCareerLock_{contactCareer.ContactId}");
        if (!string.IsNullOrEmpty(isFromId3))
        {
            return;
        }

        await _creatioBus.Publish(new Id3UpdateUserCareer(contactCareer.Id));
    }
}
