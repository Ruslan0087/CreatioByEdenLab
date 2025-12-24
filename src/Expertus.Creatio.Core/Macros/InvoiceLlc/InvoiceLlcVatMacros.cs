using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceLlc;

[Macros("InvoiceLLCVat")]
public class InvoiceLlcVatMacros : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<InvoiceLlcVatMacros> _logger;

    public InvoiceLlcVatMacros(
        IDbContext dbContext,
        ILogger<InvoiceLlcVatMacros> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);

            var vatSum = await _dbContext.Orders
                .Where(x => x.Id == recordId)
                .Select(x => x.BtcVATSum)
                .FirstOrDefaultAsync();

            if (vatSum != 0)
            {
                return Math.Round(vatSum, 2).ToString("F2") ?? string.Empty;
            }

            var orderProductVat = await _dbContext.OrderProducts
                .Where(x => x.OrderId == recordId)
                .Select(x => x.BtcVAT!.Name)
                .FirstOrDefaultAsync();

            if (string.IsNullOrEmpty(orderProductVat))
            {
                return string.Empty;
            }

            if (orderProductVat.Any(char.IsDigit))
            {
                return orderProductVat!;
            }

            var explanationTag = arguments.FirstOrDefault();
            return explanationTag == "NoExplanation" ? orderProductVat! : $"{orderProductVat}*";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the InvoiceLlcVatMacros macro");
            return string.Empty;
        }
    }
}
