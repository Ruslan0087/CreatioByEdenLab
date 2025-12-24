using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.AcceptanceActFop;

[Macros("AcceptanceActFopFromDate")]
public class AcceptanceActFopFromDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public AcceptanceActFopFromDateMacro(
        IDbContext dbContext,
        ILogger<AcceptanceActFopFromDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var contract = await FetchContractAsync(recordId);

        if (contract?.BtcOrderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        var isFieldVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.AcceptanceActFop,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.AcceptanceActFop.StartDateVisible);

        return isFieldVisible && contract.StartDate.HasValue ? $"від {contract.StartDate.Value:dd MMMM yyyy} року" : string.Empty;
    }

    private async Task<Contract?> FetchContractAsync(Guid id)
    {
        return await _dbContext.Contracts
            .Where(x => x.Id == id)
            .Select(x => new Contract
            {
                BtcOrderId = x.BtcOrderId,
                StartDate = x.StartDate
            })
            .FirstOrDefaultAsync();
    }
}
