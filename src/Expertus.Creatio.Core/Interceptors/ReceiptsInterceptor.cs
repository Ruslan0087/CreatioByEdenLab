using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ReceiptsInterceptor : BaseEntityInterceptor<BtcReceipt>
{
    private readonly IEventPublisher _eventPublisher;

    public ReceiptsInterceptor(IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public override async ValueTask AfterUpdateAsync(BtcReceipt entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        var orderChanged = changedProperties.FirstOrDefault(x => x.Property.Name == nameof(BtcReceipt.BtcOrderId));
        if (orderChanged != default)
        {
            await _eventPublisher.ReceiptOrderUpdated(entity, (Guid?)orderChanged.OldValue);
        }
    }
}
