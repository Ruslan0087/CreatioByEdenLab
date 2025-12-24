using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class LotOrganizationsInterceptor : BaseEntityInterceptor<BtcLotOrganization>
{
    private readonly IValidator<BtcLotOrganization> _validator;
    private readonly IDbContext _dbContext;

    public LotOrganizationsInterceptor(
        IValidator<BtcLotOrganization> validator,
        IDbContext dbContext)
    {
        _validator = validator;
        _dbContext = dbContext;
    }

    public override async ValueTask BeforeInsertAsync(BtcLotOrganization entity)
    {
        await SetIsOnlineSaleAllowedAsync(entity);
    }

    public override async ValueTask BeforeSaveAsync(BtcLotOrganization entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }

    private async Task SetIsOnlineSaleAllowedAsync(BtcLotOrganization lotOrganization)
    {
        if (!await _dbContext.BtcLotOrganizations
            .Where(x => x.BtcBtcLotId == lotOrganization.BtcBtcLotId && x.IsOnlineSaleAllowed)
            .AnyAsync())
        {
            lotOrganization.IsOnlineSaleAllowed = true;
        }
    }
}
