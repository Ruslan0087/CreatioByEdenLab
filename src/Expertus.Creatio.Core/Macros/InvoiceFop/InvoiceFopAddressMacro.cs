using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceFop;

[Macros("InvoiceFOPAddress")]
public class InvoiceFopAddressMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<InvoiceFopAddressMacro> _logger;

    public InvoiceFopAddressMacro(
        IDbContext dbContext,
        ILogger<InvoiceFopAddressMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);

            return await _dbContext.AccountAddresses
                .Where(x => x.AccountId == recordId && x.AddressTypeId == DbConst.Addresses.Types.Legal)
                .Select(x => x.Address)
                .FirstOrDefaultAsync() ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the InvoiceFOPAddress macro");
            return string.Empty;
        }
    }
}
