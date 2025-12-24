using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.PeriodicalsPurchaseContract;

[Macros("PeriodicalsPurchaseContractEndDate")]
public class PeriodicalsPurchaseContractEndDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseContractEndDateMacro(
        IDbContext dbContext,
        ILogger<PeriodicalsPurchaseContractEndDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var contract = (await _dbContext.Contracts
            .Select(x => new Contract
            {
                EndDate = x.EndDate,
                BtcOrderId = x.BtcOrderId
            })
            .FindAsync(recordId))!;
        if (contract.BtcOrderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        if (contract.EndDate is null)
        {
            throw new BusinessException($"EndDate is empty in contract with {recordId} id");
        }

        var contractDateVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.PeriodicalsPurchaseContract,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.PeriodicalsPurchaseContract.ContractEndDateVisible);
        return contractDateVisible ? contract.EndDate.Value.ToString(arguments[0]) : string.Empty;
    }
}
