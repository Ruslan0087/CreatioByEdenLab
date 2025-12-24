using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.PeriodicalsPurchaseContract;

[Macros("PeriodicalsPurchaseCustomerBillingInPerson")]
public sealed class PeriodicalsPurchaseCustomerBillingInPersonMacro : IMacros
{
    private readonly string _defValue = new('_', 50);
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseCustomerBillingInPersonMacro(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        var orderId = new Guid((string)value);
        var customerBillingInfo = (await _dbContext.Orders
            .Select(x => new
            {
                CustomerBillingInfoId = x.BtcClientDetailsId,
                InPerson = x.BtcClientDetails!.BtcVOsobi!
            })
            .FindAsync(orderId))!;
        return customerBillingInfo.CustomerBillingInfoId is null
            ? _defValue
            : customerBillingInfo.InPerson;
    }
}
