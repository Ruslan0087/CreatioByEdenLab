using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPEndDate")]
public class ServiceContractFopEndDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly ILocalizationStorage _localizationStorage;
    private readonly IDbContext _dbContext;

    public ServiceContractFopEndDateMacro(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        ILogger<ServiceContractFopEndDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var contract = await FetchContractAsync(recordId);

        if (contract?.BtcOrderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        var isFieldVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.ServiceContractFop,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.ServiceContractFop.EndDateVisible);

        return isFieldVisible && contract.EndDate.HasValue ? string.Format(
            _localizationStorage.Get("sys_module_reports.service_contract_fop.end_date"),
            contract.EndDate.Value.ToString("dd.MM.yyyy")) : string.Empty;
    }

    private async Task<Contract?> FetchContractAsync(Guid id)
    {
        return await _dbContext.Contracts
            .Where(x => x.Id == id)
            .Select(x => new Contract
            {
                BtcOrderId = x.BtcOrderId,
                EndDate = x.EndDate
            })
            .FirstOrDefaultAsync();
    }
}
