using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Expertus.Creatio.Core.Interceptors;

public class AccountBillingInfoInterceptor : BaseEntityInterceptor<AccountBillingInfo>
{
    private readonly IDbContext _dbContext;

    public AccountBillingInfoInterceptor(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public override async ValueTask BeforeInsertAsync(AccountBillingInfo entity)
    {
        if (entity.BtcMFO is not null)
        {
            entity.BtcBank = await FetchBankNameAsync(entity.BtcMFO);
        }
    }

    public override async ValueTask BeforeUpdateAsync(
        AccountBillingInfo entity,
        IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name is "BtcMFO") && entity.BtcMFO is not null)
        {
            entity.BtcBank = await FetchBankNameAsync(entity.BtcMFO);
        }
    }

    private async Task<string?> FetchBankNameAsync(string mFO)
    {
        return await _dbContext.Banks
            .Where(x => x.BtcCode == mFO)
            .Select(x => x.Name)
            .FirstOrDefaultAsync();
    }
}
