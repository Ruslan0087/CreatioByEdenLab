using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFopAccountVOsobi")]
public class ServiceContractFopAccountVOsobiMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopAccountVOsobiMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopAccountVOsobiMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
       var vOsobi = await _dbContext.Contracts
           .Where(x => x.Id == recordId)
           .Select(x => x.CustomerBillingInfo!.BtcVOsobi)
           .FirstOrDefaultAsync();

       return string.IsNullOrEmpty(vOsobi)
           ? "_________________________________________________________________"
           : vOsobi!;
    }
}
