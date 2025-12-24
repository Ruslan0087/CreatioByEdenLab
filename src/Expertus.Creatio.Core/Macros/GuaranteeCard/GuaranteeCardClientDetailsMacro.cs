using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.GuaranteeCard;

[Macros("GuaranteeCardClientDetails")]
public class GuaranteeCardClientDetailsMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<GuaranteeCardClientDetailsMacro> _logger;
    private readonly string _defValue = new('_', 25);

    public GuaranteeCardClientDetailsMacro(
        IDbContext dbContext,
        ILogger<GuaranteeCardClientDetailsMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var orderId = new Guid((string)value);

            var customerBillingInfo = await _dbContext.Orders
                .Select(x => new
                {
                    CustomerBillingInfoId = x.BtcClientDetailsId,
                    IBAN = x.BtcClientDetails!.BtcAccountNumber,
                    Bank = x.BtcClientDetails.BtcBank,
                    IPN = x.Account!.BtcIPN,
                    Signatory = x.BtcClientDetails.EdlSignatory,
                    Position = x.BtcClientDetails.EdlPosition
                })
                .FindAsync(orderId);

            if (customerBillingInfo?.CustomerBillingInfoId is null)
            {
                return _defValue;
            }

            var clienDetail = arguments[0] switch
            {
                "iban" => customerBillingInfo.IBAN,
                "bank" => customerBillingInfo.Bank,
                "ipn" => customerBillingInfo.IPN,
                "signatory" => customerBillingInfo.Signatory,
                "position" => customerBillingInfo.Position,
                _ => _defValue
            };

            return string.IsNullOrEmpty(clienDetail) ? _defValue : clienDetail!;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the GuaranteeCardClientDetails macro");
            return string.Empty;
        }
    }
}
