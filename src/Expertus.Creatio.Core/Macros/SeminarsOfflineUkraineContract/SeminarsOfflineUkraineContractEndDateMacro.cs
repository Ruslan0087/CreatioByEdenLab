using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOfflineUkraineContract;

[Macros("SeminarsOfflineUkraineContractEndDate")]
public class SeminarsOfflineUkraineContractEndDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SeminarsOfflineUkraineContractEndDateMacro(
        IDbContext dbContext,
        ILogger<SeminarsOfflineUkraineContractEndDateMacro> logger)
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
            DbConst.SysModuleReports.SeminarsOfflineUkraineContract,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.ContractEndDateVisible);
        return contractDateVisible ? $"та діє до {contract.EndDate.Value:dd.MM.yyyy} року" : string.Empty;
    }
}
