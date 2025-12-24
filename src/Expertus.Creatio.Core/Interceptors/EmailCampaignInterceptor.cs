using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class EmailCampaignInterceptor : BaseEntityInterceptor<EdlEmailCampaign>
{
    private readonly IEventPublisher _eventPublisher;

    public EmailCampaignInterceptor(
        IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public override async ValueTask AfterInsertAsync(EdlEmailCampaign entity)
    {
        await _eventPublisher.EmailCampaignCreated(entity);
    }

    public override async ValueTask AfterUpdateAsync(EdlEmailCampaign entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await _eventPublisher.EmailCampaignUpdated(entity, changedProperties.Select(x => x.Property.Name).ToList());
    }
}
