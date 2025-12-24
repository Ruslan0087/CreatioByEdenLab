using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Integrations.Esputnik;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Esputnik;

public class EsputnikAuthenticator : IEsputnikAuthenticator
{
    private readonly IDbContext _dbContext;

    public EsputnikAuthenticator(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<EsputnikAuthData> GetEsputnikAuthAsync(Guid accountId, CancellationToken cancellationToken)
    {
        var account = await _dbContext.EsputnikAccounts.FindAsync(accountId, cancellationToken);
        if (account is null)
        {
            throw new Exception($"Esputnik account with Id {accountId} not exists");
        }

        return new EsputnikAuthData
        {
            Login = account.Login!,
            Password = account.ApiKey!
        };
    }

    public Task RevokeAsync(Guid accountId)
    {
        return Task.CompletedTask;
    }
}
