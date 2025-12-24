using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.DbLicenseAgreementExpertPlatforms;

[Macros("DbLicenseAgreementExpertPlatformsStartDate")]
public class DbLicenseAgreementExpertPlatformsStartDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public DbLicenseAgreementExpertPlatformsStartDateMacro(
        IDbContext dbContext,
        ILogger<DbLicenseAgreementExpertPlatformsStartDateMacro> logger)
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

        var startDate = await GetSettingValueAsync<DateTime?>(
            DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms,
            orderId.Value,
            DbConst.PrintFormSettings.DbLicenseAgreementExpertPlatforms.ContractStartDate);

        if (startDate is null)
        {
            throw new BusinessException($"The date of the contract is empty in print form settings for {orderId} order");
        }

        return $"{startDate:dd.MM.yyyy} року";
    }
}
