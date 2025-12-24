using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.InvoiceLlc;

[Macros("InvoiceLlcVatExplanation")]
public class InvoiceLlcVatExplanationMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<InvoiceLlcVatExplanationMacro> _logger;

    public InvoiceLlcVatExplanationMacro(
        IDbContext dbContext,
        ILogger<InvoiceLlcVatExplanationMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);
            var explanation = string.Empty;

            var orderProductVatId = await _dbContext.OrderProducts
                .Where(x => x.OrderId == recordId)
                .Select(x => x.BtcVAT!.Id)
                .FirstOrDefaultAsync();

            if (orderProductVatId == DbConst.VATs.WithoutVAT)
            {
                explanation = "* Пільга згідно з ПКУ (розділ V, ст.197, п.197.1, пп. 197.1.25)";
            }

            if (orderProductVatId == DbConst.VATs.NoVAT)
            {
                explanation = "* Не об'єкт ПДВ згідно пп. 196.1.6 ПКУ";
            }

            return explanation;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the InvoiceLlcVatExplanationMacro macro");
            return string.Empty;
        }
    }
}
