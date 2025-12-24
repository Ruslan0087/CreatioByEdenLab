using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceFop;

[Macros("InvoiceFOPProductUnit")]
public class InvoiceFopProductUnitMacro : BaseOrderSettingPrintFormMacro
{
    public InvoiceFopProductUnitMacro(
        IDbContext dbContext,
        ILogger<InvoiceFopProductUnitMacro> logger)
        : base(dbContext, logger)
    {
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var usePiecesUnit = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.InvoiceFop,
            recordId,
            DbConst.PrintFormSettings.InvoiceFop.UsePiecesUnit);

        return usePiecesUnit ? "шт." : "послуга";
    }
}
