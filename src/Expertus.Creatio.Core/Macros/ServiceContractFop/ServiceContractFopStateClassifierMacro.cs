using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPStateClassifier")]
public class ServiceContractFopStateClassifierMacro : BaseOrderSettingPrintFormMacro
{
    private readonly ILocalizationStorage _localizationStorage;
    private readonly IDbContext _dbContext;

    public ServiceContractFopStateClassifierMacro(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        ILogger<ServiceContractFopStateClassifierMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var stateClassifierId = await GetSettingValueAsync<Guid?>(
            DbConst.SysModuleReports.ServiceContractFop,
            recordId,
            DbConst.PrintFormSettings.ServiceContractFop.StateClassifier);

        if (stateClassifierId is null)
        {
            return _localizationStorage.Get("sys_module_reports.service_contract_fop.state_classifier_empty");
        }

        var stateClassifier = await FetchStateClassifierAsync(stateClassifierId.Value);

        return stateClassifier is null
            ? _localizationStorage.Get("sys_module_reports.service_contract_fop.state_classifier_empty")
            : string.Format(
                _localizationStorage.Get("sys_module_reports.service_contract_fop.state_classifier_filled"),
                stateClassifier.Code,
                stateClassifier.Name);
    }

    private async Task<StateProductAndServiceClassifier?> FetchStateClassifierAsync(Guid stateClassifierId)
    {
        return await _dbContext.StateClassifiers
            .Where(x => x.Id == stateClassifierId)
            .Select(x => new StateProductAndServiceClassifier
            {
                Name = x.Name,
                Code = x.Code
            })
            .FirstOrDefaultAsync();
    }
}
