using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.AcceptanceActFop;

[Macros("AcceptanceActFopProductUnit")]
public class AcceptanceActFopProductUnitMacro : BaseOrderSettingPrintFormMacro
{
    public AcceptanceActFopProductUnitMacro(
        IDbContext dbContext,
        ILogger<AcceptanceActFopProductUnitMacro> logger)
        : base(dbContext, logger)
    {
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var usePiecesUnit = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.AcceptanceActFop,
            recordId,
            DbConst.PrintFormSettings.AcceptanceActFop.UsePiecesUnit);

        return usePiecesUnit ? "шт." : "послуга";
    }
}
