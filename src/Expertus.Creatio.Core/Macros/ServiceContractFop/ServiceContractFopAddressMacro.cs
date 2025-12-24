using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPAddress")]
public class ServiceContractFopAddressMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopAddressMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopAddressMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        return await _dbContext.AccountAddresses
            .Where(x => x.AccountId == recordId && x.AddressTypeId == DbConst.Addresses.Types.Legal)
            .Select(x => x.Address)
            .FirstOrDefaultAsync() ?? string.Empty;
    }
}
