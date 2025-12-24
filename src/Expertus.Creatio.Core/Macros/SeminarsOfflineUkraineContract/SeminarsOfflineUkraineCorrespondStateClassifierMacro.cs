using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOfflineUkraineContract;

[Macros("SeminarsOfflineUkraineCorrespondStateClassifier")]
public class SeminarsOfflineUkraineCorrespondStateClassifierMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public SeminarsOfflineUkraineCorrespondStateClassifierMacro(
        IDbContext dbContext,
        ILogger<SeminarsOfflineUkraineCorrespondStateClassifierMacro> logger)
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

        var stateClassifierId = await GetSettingValueAsync<Guid?>(
            DbConst.SysModuleReports.SeminarsOfflineUkraineContract,
            orderId.Value,
            DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.StateClassifier);

        if (stateClassifierId is null)
        {
            throw new BusinessException($"The state classifier id is empty in print form settings for {orderId} order");
        }

        var stateClassifierEntity = await GetStateClassifierAsync(stateClassifierId.Value);

        if (stateClassifierEntity is null)
        {
            throw new EntityNotFoundException("state_product_and_service_classifier", stateClassifierId.Value);
        }

        return $"\u00a0за кодом ДК 021:2015 {stateClassifierEntity.Code} {stateClassifierEntity.Name}";
    }

    private async Task<StateProductAndServiceClassifier?> GetStateClassifierAsync(Guid stateClassifierId)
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
