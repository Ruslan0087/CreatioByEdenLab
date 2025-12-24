using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPPeriod")]
public class ServiceContractFopPeriodMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopPeriodMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopPeriodMacro> logger)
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
            DbConst.SysModuleReports.ServiceContractFop,
            orderProduct.OrderId.Value,
            DbConst.PrintFormSettings.ServiceContractFop.PeriodVisible);

        return isFieldVisible && orderProduct.BtcDateStart.HasValue
            ? $", з {orderProduct.BtcDateStart.Value:dd.MM.yyyy}"
            : string.Empty;
    }

    private async Task<OrderProduct?> FetchOrderProductAsync(Guid id)
    {
        return await _dbContext.OrderProducts
            .Where(x => x.Id == id)
            .Select(x => new OrderProduct
            {
                OrderId = x.OrderId,
                BtcDateStart = x.BtcDateStart
            })
            .FirstOrDefaultAsync();
    }
}
