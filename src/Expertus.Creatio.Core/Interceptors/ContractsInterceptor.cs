using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ContractsInterceptor : BaseEntityInterceptor<Contract>
{
    public override ValueTask BeforeInsertAsync(Contract entity)
    {
        entity.SetConsignee(entity.BtcContactId);

        return default;
    }

    public override ValueTask BeforeUpdateAsync(Contract entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Contract.BtcContactId)))
        {
            entity.SetConsignee(entity.BtcContactId);
        }

        return default;
    }
}
