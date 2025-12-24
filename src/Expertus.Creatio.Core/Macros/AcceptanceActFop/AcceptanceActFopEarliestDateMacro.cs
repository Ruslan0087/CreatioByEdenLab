using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.AcceptanceActFop;

[Macros("AcceptanceActFopEarliestDate")]
public class AcceptanceActFopEarliestDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public AcceptanceActFopEarliestDateMacro(
        IDbContext dbContext,
        ILogger<AcceptanceActFopEarliestDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var orderId = await FetchOrderAsync(recordId);

        if (orderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        var startDateValue = await FetchStartDateAsync(orderId);

        var isFieldVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.AcceptanceActFop,
            orderId.Value,
            DbConst.PrintFormSettings.AcceptanceActFop.StartDateVisible);

        return isFieldVisible && startDateValue.HasValue ? $"{startDateValue.Value:dd.MM.yyyy} року" : string.Empty;
    }

    private async Task<Guid?> FetchOrderAsync(Guid id)
    {
        return await _dbContext.Contracts
            .Where(x => x.Id == id)
            .Select(x => x.BtcOrderId)
            .FirstOrDefaultAsync();
    }

    private async Task<DateTime?> FetchStartDateAsync(Guid? orderId)
    {
        return (await _dbContext.OrderProducts
            .AsNoTracking()
            .OrderBy(x => x.BtcDateStart)
            .FirstOrDefaultAsync(x => x.OrderId == orderId))?.BtcDateStart;
    }
}
