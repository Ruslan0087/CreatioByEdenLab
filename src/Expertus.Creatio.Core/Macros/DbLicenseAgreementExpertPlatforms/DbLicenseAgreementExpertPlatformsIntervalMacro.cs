using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.DbLicenseAgreementExpertPlatforms;

[Macros("DbLicenseAgreementExpertPlatformsInterval")]
public class DbLicenseAgreementExpertPlatformsIntervalMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public DbLicenseAgreementExpertPlatformsIntervalMacro(
        IDbContext dbContext,
        ILogger<DbLicenseAgreementExpertPlatformsIntervalMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var orderProduct = await _dbContext.OrderProducts
            .Select(x => new
            {
                x.OrderId,
                x.BtcInterval
            })
            .FindAsync(recordId);

        if (orderProduct?.OrderId is null)
        {
            throw new BusinessException($"Order is empty in order product with {recordId} id");
        }

        var isFieldVisible = await GetSettingValueAsync<bool>(
            DbConst.SysModuleReports.DbLicenseAgreementExpertPlatforms,
            orderProduct.OrderId.Value,
            DbConst.PrintFormSettings.DbLicenseAgreementExpertPlatforms.IntervalVisible);

        return isFieldVisible ? $" {orderProduct.BtcInterval} міс." : string.Empty;
    }
}
