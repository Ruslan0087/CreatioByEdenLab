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

[Macros("PeriodicalsPurchaseOrderProductPeriod")]
public class PeriodicalsPurchaseOrderProductPeriodMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseOrderProductPeriodMacro(
        IDbContext dbContext,
        ILogger<PeriodicalsPurchaseOrderProductPeriodMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var orderProduct = (await _dbContext.OrderProducts
            .AsNoTracking()
            .Select(x => new OrderProduct
            {
                BtcDateStart = x.BtcDateStart,
                OrderId = x.OrderId
            })
            .FindAsync(recordId))!;
        if (orderProduct.OrderId is null)
        {
            throw new BusinessException($"Order is empty in order product with {recordId} id");
        }

        if (orderProduct.BtcDateStart is null)
        {
            throw new BusinessException($"BtcDateStart is empty in order product with {recordId} id");
        }

        var contractDateVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.PeriodicalsPurchaseContract,
            orderProduct.OrderId!.Value,
            DbConst.PrintFormSettings.PeriodicalsPurchaseContract.TablePartPeriodVisible);
        return contractDateVisible ? orderProduct.BtcDateStart.Value.ToString("з dd.MM.yyyy") : string.Empty;
    }
}
