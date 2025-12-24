using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.SeminarsOnlineContract;

[Macros("SeminarsOnlineProductsCalculation")]
public class SeminarsOnlineProductsCalculationMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<SeminarsOnlineProductsCalculationMacro> _logger;

    public SeminarsOnlineProductsCalculationMacro(
        IDbContext dbContext,
        ILogger<SeminarsOnlineProductsCalculationMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);
            var necessaryData = arguments[0];
            var leadFormatId = FetchProductFormatByTag(arguments[1]);
            var mainProductTypeId = FetchMainProductTypeByTag(arguments[2]);

            var calculatedValues = await GetOrderProductCalculatedValuesAsync(recordId, leadFormatId, mainProductTypeId);
            var numberFormat = "F2";

            switch (necessaryData)
            {
                case "NoVat":
                    return calculatedValues.NoVatValue.ToString(numberFormat);
                case "Tax":
                    return calculatedValues.TaxValue.ToString(numberFormat);
                case "Sum":
                    var totalSum = calculatedValues.NoVatValue + calculatedValues.TaxValue;
                    return totalSum.ToString(numberFormat);
                default:
                    throw new ArgumentException("Unsupported macro type", "arguments[0]");
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the SeminarsOnlineProductsCalculationMacro macro");
            return string.Empty;
        }
    }

    private async Task<(decimal NoVatValue, decimal TaxValue)> GetOrderProductCalculatedValuesAsync(Guid contractId, Guid leadFormatId, Guid mainProductTypeId)
    {
        var orderProductsCalculatedValues = await _dbContext.OrderProducts
            .Where(x => x.ContractId == contractId &&
                x.Product != null &&
                x.Product!.BtcProductTypeId == DbConst.Products.NomenclatureTypes.SeminarServices &&
                x.Product.BtcLeadProduct != null &&
                x.Product!.BtcLeadProduct.BtcFormatProductId == leadFormatId &&
                x.Product.BtcLeadProduct.BtcMainProduct2 != null &&
                x.Product!.BtcLeadProduct!.BtcMainProduct2!.BtcMainProductTypeId == mainProductTypeId)
            .Select(x => new
            {
                PriceWithoutVAT = x.BtcPriceWithoutVAT,
                x.TaxAmount
            })
            .ToListAsync();

        return (Math.Round(orderProductsCalculatedValues.Sum(x => x.PriceWithoutVAT), 2),
                Math.Round(orderProductsCalculatedValues.Sum(x => x.TaxAmount), 2));
    }

    private Guid FetchProductFormatByTag(string formatTag)
    {
        return formatTag switch
        {
            "OffUkr" => DbConst.Products.Formats.OfflineSeminarUkraine,
            "OffKiev" => DbConst.Products.Formats.OfflineSeminarKyiv,
            "On" => DbConst.Products.Formats.OnlineSeminar,
            "OnSchool" => DbConst.Products.Formats.OnlineSchool,
            _ => throw new ArgumentException("Unsupported value", nameof(formatTag))
        };
    }

    private Guid FetchMainProductTypeByTag(string mainProductTypeTag)
    {
        return mainProductTypeTag switch
        {
            "Sem" => DbConst.Products.MainProductTypes.Seminars,
            "School" => DbConst.Products.MainProductTypes.Schools,
            _ => throw new ArgumentException("Unsupported value", nameof(mainProductTypeTag))
        };
    }
}
