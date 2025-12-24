using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Data.Integrations.Esputnik;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Esputnik;

public class EsputnikCachedAuthenticator : IEsputnikAuthenticator
{
    private readonly string _cacheKey = "Esputnik_";
    private readonly IEsputnikAuthenticator _esputnikAuthenticator;
    private readonly IDistributedCache _distributedCache;

    public EsputnikCachedAuthenticator(
        IEsputnikAuthenticator esputnikAuthenticator,
        IDistributedCache distributedCache)
    {
        _esputnikAuthenticator = esputnikAuthenticator;
        _distributedCache = distributedCache;
    }

    public async Task<EsputnikAuthData> GetEsputnikAuthAsync(Guid accountId, CancellationToken cancellationToken)
    {
        var authData = await _distributedCache.GetOrCreateStringAsync(
            _cacheKey + accountId,
            async ct =>
            {
                var authData = await _esputnikAuthenticator.GetEsputnikAuthAsync(accountId, ct);
                return JsonSerializer.Serialize(authData);
            },
            cancellationToken: cancellationToken);

        return JsonSerializer.Deserialize<EsputnikAuthData>(authData);
    }

    public async Task RevokeAsync(Guid accountId)
    {
        await _distributedCache.RemoveAsync(_cacheKey + accountId);
    }
}
