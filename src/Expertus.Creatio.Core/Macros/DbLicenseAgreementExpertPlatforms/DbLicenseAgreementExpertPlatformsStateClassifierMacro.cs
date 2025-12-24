using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOfflineContract;

[Macros("DbLicenseAgreementExpertPlatformsStateClassifier")]
public class DbLicenseAgreementExpertPlatformsStateClassifierMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public DbLicenseAgreementExpertPlatformsStateClassifierMacro(
        IDbContext dbContext,
        ILogger<DbLicenseAgreementExpertPlatformsStateClassifierMacro> logger)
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

        var stateClassifierVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms,
            orderId.Value,
            DbConst.PrintFormSettings.DbLicenseAgreementExpertPlatforms.StateClassifier);

        return stateClassifierVisible ? "\u00a0за кодом ДК 021:2015 48610000-7 Системи баз даних" : string.Empty;
    }
}
