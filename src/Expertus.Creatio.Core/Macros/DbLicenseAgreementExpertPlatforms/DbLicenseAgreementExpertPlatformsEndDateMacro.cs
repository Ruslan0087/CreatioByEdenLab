using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.DbLicenseAgreementExpertPlatforms;

[Macros("DbLicenseAgreementExpertPlatformsEndDate")]
public class DbLicenseAgreementExpertPlatformsEndDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public DbLicenseAgreementExpertPlatformsEndDateMacro(
        IDbContext dbContext,
        ILogger<DbLicenseAgreementExpertPlatformsEndDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var contract = await _dbContext.Contracts
            .Select(x => new
            {
                x.BtcOrderId,
                x.EndDate
            })
            .FindAsync(recordId);

        if (contract?.BtcOrderId is null)
        {
            throw new BusinessException($"BtcOrder is empty in contract with {recordId} id");
        }

        if (contract.EndDate is null)
        {
            throw new BusinessException($"EndDate is empty in contract with {recordId} id");
        }

        var contractDateVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms,
            contract.BtcOrderId.Value,
            DbConst.PrintFormSettings.DbLicenseAgreementExpertPlatforms.ContractEndDateVisible);

        return contractDateVisible ? $"{contract.EndDate.Value:dd.MM.yyyy} року але у будь-якому разі до " : string.Empty;
    }
}
