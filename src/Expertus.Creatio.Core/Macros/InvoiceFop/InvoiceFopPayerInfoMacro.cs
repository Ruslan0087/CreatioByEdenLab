using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceFop;

[Macros("InvoiceFopPayerInfo")]
public class InvoiceFopPayerInfoMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<InvoiceFopPayerInfoMacro> _logger;

    public InvoiceFopPayerInfoMacro(
        IDbContext dbContext,
        ILogger<InvoiceFopPayerInfoMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);

            var payerInfo = await _dbContext.Orders
                .Where(x => x.Id == recordId)
                .Select(x => new { AccountName = x.Account!.BtcFullName, ContactName = x.Contact!.Name })
                .FirstOrDefaultAsync();

            return payerInfo?.AccountName ?? payerInfo?.ContactName ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the InvoiceFopPayerInfoMacro macro");
            return string.Empty;
        }
    }
}
