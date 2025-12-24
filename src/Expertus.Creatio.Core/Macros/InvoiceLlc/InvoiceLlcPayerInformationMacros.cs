using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceLlc;

[Macros("InvoiceLLCPayerInfo")]
public class InvoiceLlcPayerInformationMacros : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<InvoiceLlcPayerInformationMacros> _logger;

    public InvoiceLlcPayerInformationMacros(
        IDbContext dbContext,
        ILogger<InvoiceLlcPayerInformationMacros> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);
            var order = await _dbContext.Orders
                .Include(x => x.Account)
                .Include(x => x.Contact)
                .Where(x => x.Id == recordId)
                .FirstOrDefaultAsync();

            if (order is null)
            {
                throw new EntityNotFoundException("Order", recordId);
            }

            if (order.Account is not null)
            {
                return $"ЄДРПОУ: {order.Account.BtcEDRPOU1}, {order.Account.BtcFullName}";
            }

            if (order.Contact is not null)
            {
                return order.Contact.Name ?? string.Empty;
            }

            return string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the InvoiceLlcPayerInformationMacros macro");
            return string.Empty;
        }
    }
}
