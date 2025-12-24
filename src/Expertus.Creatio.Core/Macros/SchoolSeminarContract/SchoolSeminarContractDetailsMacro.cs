using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SchoolSeminarContract;

[Macros("SchoolSeminarContractDetails")]
public class SchoolSeminarContractDetailsMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<SchoolSeminarContractDetailsMacro> _logger;

    public SchoolSeminarContractDetailsMacro(
        IDbContext dbContext,
        ILogger<SchoolSeminarContractDetailsMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var orderId = new Guid((string)value);

            var productsList = await _dbContext.OrderProducts
                .Where(x => x.OrderId == orderId && x.ProductId != null)
                .Select(x => x.ProductId)
                .ToListAsync();

            if (productsList.Count == 0)
            {
                return string.Empty;
            }

            var nomenclatureAndContractDetails =
                await FetchNomenclatureAndContractDetailsAsync(productsList.Select(x => x!.Value).ToList());

            if (nomenclatureAndContractDetails.Count == 0)
            {
                return string.Empty;
            }

            return arguments[0] switch
            {
                "details" => FormDetailsText(nomenclatureAndContractDetails),
                "contracts" => FormContractNumbersText(nomenclatureAndContractDetails.Select(x => x.ContractNumber!).ToList()),
                _ => string.Empty
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the SchoolSeminarContractDetailsMacro macro");
            return string.Empty;
        }
    }

    private async Task<List<EdlNomenclatureAndContractDetail>> FetchNomenclatureAndContractDetailsAsync(List<Guid> nomenclatureIds)
    {
        var orderProducts = await _dbContext.NomenclatureAndContractDetails
            .Where(x => nomenclatureIds.Contains(x.NomenclatureId) && x.IsActual)
            .ToListAsync();

        return orderProducts;
    }

    private string FormDetailsText(List<EdlNomenclatureAndContractDetail> nomenclatureAndContractDetails)
    {
        var contractDateFormat = "d MMMM yyyy";
        var culture = new CultureInfo("uk-UA");
        var textBuilder = new StringBuilder();

        foreach (var detail in nomenclatureAndContractDetails)
        {
            if (textBuilder.Length > 0)
            {
                textBuilder.Append("\u00A0та\u00A0");
            }

            textBuilder.Append(
                $"{detail.ContractDate.ToString(contractDateFormat, culture)} року № " +
                $"{detail.ContractNumber}  (далі – " +
                $"Договір № {detail.ContractNumber} )");
        }

        return textBuilder.ToString();
    }

    private string FormContractNumbersText(List<string> contractNumbersList)
    {
        return string.Join("\u00A0та\u00A0", contractNumbersList.Select(x => $"№ {x}"));
    }
}
