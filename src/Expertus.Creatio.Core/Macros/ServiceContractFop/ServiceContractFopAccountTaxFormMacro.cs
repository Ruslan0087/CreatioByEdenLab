using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPAccountTaxForm")]
public class ServiceContractFopAccountTaxFormMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopAccountTaxFormMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopAccountTaxFormMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
    }

    protected override async Task<string> GetValueInternalAsync(Guid recordId, string[] arguments)
    {
        var accountTaxFormId = await GetSettingValueAsync<Guid?>(
            DbConst.SysModuleReports.ServiceContractFop,
            recordId,
            DbConst.PrintFormSettings.ServiceContractFop.AccountTaxForm);

        return accountTaxFormId is not null
            ? await GetAccountTaxFormNameAsync(accountTaxFormId.Value)
            : string.Empty;
    }

    private async Task<string> GetAccountTaxFormNameAsync(Guid accountTaxFormId)
    {
        return await _dbContext.AccountTaxForms
            .WithCulture(DbConst.SysCultures.UA)
            .Where(x => x.Id == accountTaxFormId)
            .Select(x => x.Name)
            .FirstOrDefaultAsync() ?? string.Empty;
    }
}
