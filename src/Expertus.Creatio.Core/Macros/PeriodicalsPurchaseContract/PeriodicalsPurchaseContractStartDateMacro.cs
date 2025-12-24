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

[Macros("PeriodicalsPurchaseContractStartDate")]
public class PeriodicalsPurchaseContractStartDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseContractStartDateMacro(
        IDbContext dbContext,
        ILogger<PeriodicalsPurchaseContractStartDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var contract = (await _dbContext.Contracts
            .AsNoTracking()
            .Select(x => new Contract
            {
                StartDate = x.StartDate,
                BtcOrderId = x.BtcOrderId
            })
            .FindAsync(recordId))!;
        if (contract.BtcOrderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        if (contract.StartDate is null)
        {
            throw new BusinessException($"StartDate is empty in contract with {recordId} id");
        }

        var contractDateVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.PeriodicalsPurchaseContract,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.PeriodicalsPurchaseContract.ContractStartDateVisible);
        return contractDateVisible ? contract.StartDate.Value.ToString(arguments[0]) : string.Empty;
    }
}
