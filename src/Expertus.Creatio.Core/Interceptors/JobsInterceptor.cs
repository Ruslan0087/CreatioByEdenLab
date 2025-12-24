using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class JobsInterceptor : BaseEntityInterceptor<Job>
{
    private readonly IId3Service _id3Service;
    private readonly IEventPublisher _eventPublisher;

    public JobsInterceptor(
        IId3Service id3Service,
        IEventPublisher eventPublisher)
    {
        _id3Service = id3Service;
        _eventPublisher = eventPublisher;
    }

    public override async ValueTask BeforeInsertAsync(Job entity)
    {
        await GenerateCodeAsync(entity);
    }

    public override async ValueTask AfterInsertAsync(Job entity)
    {
        await _eventPublisher.JobCreated(entity);
    }

    public override async ValueTask AfterUpdateAsync(Job entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await _eventPublisher.JobUpdated(entity);
    }

    private async Task GenerateCodeAsync(Job entity)
    {
        if (!string.IsNullOrEmpty(entity.BtcJobId3))
        {
            return;
        }

        var code = await _id3Service.GenerateJobCode();
        entity.BtcJobId3 = code;
    }
}
