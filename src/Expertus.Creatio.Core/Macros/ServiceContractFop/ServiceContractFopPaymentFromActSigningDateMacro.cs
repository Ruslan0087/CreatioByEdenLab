using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPPaymentFromActSigningDate")]
public class ServiceContractFopPaymentFromActSigningDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly ILocalizationStorage _localizationStorage;

    public ServiceContractFopPaymentFromActSigningDateMacro(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        ILogger<ServiceContractFopPaymentFromActSigningDateMacro> logger)
        : base(dbContext, logger)
    {
        _localizationStorage = localizationStorage;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        return await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.ServiceContractFop,
            recordId,
            DbConst.PrintFormSettings.ServiceContractFop.PaymentFromActSigningDate)
            ? _localizationStorage.Get("sys_module_reports.service_contract_fop.payment_from_act_signing_date")
            : _localizationStorage.Get("sys_module_reports.service_contract_fop.payment_from_invoice_signing_date");
    }
}
