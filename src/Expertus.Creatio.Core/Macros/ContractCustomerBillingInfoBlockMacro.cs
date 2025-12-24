using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros;

[Macros("ContractCustomerBillingInfoBlock")]
public class ContractCustomerBillingInfoBlockMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<ContractCustomerBillingInfoBlockMacro> _logger;

    public ContractCustomerBillingInfoBlockMacro(
        IDbContext dbContext,
        ILogger<ContractCustomerBillingInfoBlockMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            var recordId = new Guid((string)value);
            var customerInfo = await _dbContext.Contracts
                .Select(x => new
                {
                    x.CustomerBillingInfoId,
                    Bank = x.CustomerBillingInfo!.BtcBank,
                    IBAN = x.CustomerBillingInfo!.BtcAccountNumber,
                    EDRPOU = x.Account!.BtcEDRPOU1,
                    x.Account!.Phone,
                    x.AccountId,
                    IPN = x.Account.BtcIPN
                })
                .FindAsync(recordId);

            if (customerInfo!.CustomerBillingInfoId is null)
            {
                return string.Empty;
            }

            var address = await FetchAccountAddressAsync(customerInfo.AccountId);
            var email = await FetchAccountPrimaryEmailAsync(customerInfo.AccountId);

            var customerInfoBlock = $"""
            {address}
            ЄДРПОУ {customerInfo.EDRPOU} ІПН {customerInfo.IPN}
            IBAN {customerInfo.IBAN} {customerInfo.Bank}
            Тел: {customerInfo.Phone}
            e-mail: {email}
            """;

            return customerInfoBlock;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the {@MacroName} macro", GetType().Name);
            return string.Empty;
        }
    }

    private async Task<string> FetchAccountAddressAsync(Guid? accountId)
    {
        return await _dbContext.AccountAddresses
            .Where(x => x.AccountId == accountId && x.AddressTypeId == DbConst.Addresses.Types.Legal)
            .Select(x => x.Address)
            .FirstOrDefaultAsync() ?? string.Empty;
    }

    private async Task<string> FetchAccountPrimaryEmailAsync(Guid? accountId)
    {
        return await _dbContext.AccountCommunications
            .Where(x => x.AccountId == accountId &&
                x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)
            .Select(x => x.Number)
            .FirstOrDefaultAsync() ?? string.Empty;
    }
}
