using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceLlc;

[Macros("InvoiceLLCPeriod")]
public class InvoiceLlcPeriodMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public InvoiceLlcPeriodMacro(
        IDbContext dbContext,
        ILogger<InvoiceLlcPeriodMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var orderProduct = await FetchOrderProductAsync(recordId);

        if (orderProduct?.OrderId is null)
        {
            throw new BusinessException($"Order is empty in order product with {recordId} id");
        }

        var isFieldVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.InvoiceLlc,
            orderProduct.OrderId.Value,
            DbConst.PrintFormSettings.InvoiceLlc.IntervalVisible);

        return isFieldVisible ? $" {orderProduct.BtcInterval} міс." : string.Empty;
    }

    private async Task<OrderProduct?> FetchOrderProductAsync(Guid id)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.Id == id)
            .Select(x => new OrderProduct
            {
                OrderId = x.OrderId,
                BtcInterval = x.BtcInterval
            })
            .FirstOrDefaultAsync();
    }
}
