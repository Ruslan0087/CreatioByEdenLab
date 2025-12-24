using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOnlineContract;

[Macros("SeminarsOnlineContractStartDate")]
public class SeminarsOnlineContractStartDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SeminarsOnlineContractStartDateMacro(
        IDbContext dbContext,
        ILogger<SeminarsOnlineContractStartDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var orderId = await _dbContext.Contracts
            .Select(x => x.BtcOrderId)
            .FindAsync(recordId);
        if (orderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        var startDate = await GetSettingValueAsync<DateTime?>(
            DbConst.SysModuleReports.SeminarsOnlineContract,
            orderId.Value,
            DbConst.PrintFormSettings.SeminarsOnlineContract.ContractStartDate);

        if (startDate is null)
        {
            throw new BusinessException($"The date of the contract is empty in print form settings for {recordId} order");
        }

        return $"{startDate:dd.MM.yyyy} року";
    }
}
