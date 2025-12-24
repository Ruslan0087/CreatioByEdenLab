using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.Calculation;

[Macros("CalculationOrderStartDate")]
public class CalculationOrderStartDateMacros : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public CalculationOrderStartDateMacros(
        IDbContext dbContext,
        ILogger<CalculationOrderStartDateMacros> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var startDate = await GetSettingValueAsync<DateTime?>(
            DbConst.SysModuleReports.Calculation,
            recordId,
            DbConst.PrintFormSettings.Calculation.ContractStartDate);

        if (startDate is null)
        {
            throw new BusinessException($"The date of the contract is empty in print from settings for {recordId} order");
        }

        return $" ВІД {startDate:dd.MM.yyyy} року";
    }
}
