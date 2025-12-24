using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.PeriodicalsPurchaseContract;

[Macros("PeriodicalsPurchaseContractPrimaryEmail")]
public sealed class PeriodicalsPurchaseContractPrimaryEmailMacro : IMacros
{
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseContractPrimaryEmailMacro(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        var accountId = new Guid((string)value);
        return await _dbContext.AccountCommunications
            .Where(x => x.AccountId == accountId && x.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail)
            .Select(x => x.Number)
            .FirstOrDefaultAsync() ?? string.Empty;
    }
}
