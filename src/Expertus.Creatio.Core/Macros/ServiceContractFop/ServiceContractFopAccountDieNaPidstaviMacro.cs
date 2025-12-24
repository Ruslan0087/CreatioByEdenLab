using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFopAccountDieNaPidstavi")]
public class ServiceContractFopAccountDieNaPidstaviMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopAccountDieNaPidstaviMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopAccountDieNaPidstaviMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
       var dieNaPidstavi = await _dbContext.Contracts
           .Where(x => x.Id == recordId)
           .Select(x => x.CustomerBillingInfo!.BtcDieNaPidstavi)
           .FirstOrDefaultAsync();

       return string.IsNullOrEmpty(dieNaPidstavi)
           ? "_________________________________________________________________"
           : dieNaPidstavi!;
    }
}
