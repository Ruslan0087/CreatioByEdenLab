using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SchoolSeminarContract;

[Macros("SchoolSeminarPaymentWithinThirtyDays")]
public class SchoolSeminarPaymentWithinThirtyDaysMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SchoolSeminarPaymentWithinThirtyDaysMacro(
        IDbContext dbContext,
        ILogger<SchoolSeminarPaymentWithinThirtyDaysMacro> logger)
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

        var paymentActVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.SchoolSeminarContract,
            orderId.Value,
            DbConst.PrintFormSettings.SchoolSeminarContract.PaymentWithinThirtyDaysVisible);

        return paymentActVisible
            ? "не пізніше, ніж за 3 банківські дні, до дати початку надання ПОСЛУГ"
            : "не пізніше, 30 днів після дати закінчення надання послуг";
    }
}
