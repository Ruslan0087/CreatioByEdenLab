using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.ServiceContractFop;

[Macros("ServiceContractFOPDate")]
public class ServiceContractFopDateMacro : BaseOrderSettingPrintFormMacro
{
    private readonly IDbContext _dbContext;

    public ServiceContractFopDateMacro(
        IDbContext dbContext,
        ILogger<ServiceContractFopDateMacro> logger)
        : base(dbContext, logger)
    {
        _dbContext = dbContext;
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
            DbConst.PrintFormSettings.ServiceContractFop.StartDateVisible);

        return isFieldVisible && contract.StartDate.HasValue ? $"{contract.StartDate.Value:dd MMMM yyyy} року" : string.Empty;
    }

    private async Task<Contract?> FetchContractAsync(Guid id)
    {
        return await _dbContext.Contracts
            .Where(x => x.Id == id)
            .Select(x => new Contract
            {
                BtcOrderId = x.BtcOrderId,
                StartDate = x.StartDate
            })
            .FirstOrDefaultAsync();
    }
}
