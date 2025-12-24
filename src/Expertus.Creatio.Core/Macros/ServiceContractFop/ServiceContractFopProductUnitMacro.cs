using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPProductUnit")]
public class ServiceContractFopProductUnitMacro : BaseOrderSettingPrintFormMacro
{
    public ServiceContractFopProductUnitMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopProductUnitMacro> logger)
        : base(dbContext, logger)
    {
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var usePiecesUnit = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.ServiceContractFop,
            recordId,
            DbConst.PrintFormSettings.ServiceContractFop.UsePiecesUnit);

        return usePiecesUnit ? "шт." : "послуга";
    }
}
