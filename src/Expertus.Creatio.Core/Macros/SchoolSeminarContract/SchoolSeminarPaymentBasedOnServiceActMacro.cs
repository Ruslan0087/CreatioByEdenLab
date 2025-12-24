using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SchoolSeminarContract;

[Macros("SchoolSeminarPaymentBasedOnServiceAct")]
public class SchoolSeminarPaymentBasedOnServiceActMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SchoolSeminarPaymentBasedOnServiceActMacro(
        IDbContext dbContext,
        ILogger<SchoolSeminarPaymentBasedOnServiceActMacro> logger)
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
            DbConst.PrintFormSettings.SchoolSeminarContract.PaymentBasedOnServiceActVisible);

        return paymentActVisible ? "цього Договору або рахунку" : "акту надання послуг";
    }
}
