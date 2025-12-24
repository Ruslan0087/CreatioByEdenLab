using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOfflineContract;

[Macros("SeminarsOfflineContractEndDate")]
public class SeminarsOfflineContractEndDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SeminarsOfflineContractEndDateMacro(
        IDbContext dbContext,
        ILogger<SeminarsOfflineContractEndDateMacro> logger)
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
            DbConst.SysModuleReports.SeminarsOfflineContract,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.SeminarsOfflineContract.ContractEndDateVisible);
        return contractDateVisible ? $"\u00a0та діє до {contract.EndDate.Value:dd.MM.yyyy} року" : string.Empty;
    }
}
