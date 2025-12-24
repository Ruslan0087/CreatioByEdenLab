using Expertus.Creatio.Abstractions.Clients.Id3;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Clients.Id3;

public class Id3CachedAuthenticator : IId3Authenticator
{
    private readonly IId3Authenticator _id3Authenticator;
    private readonly IDistributedCache _distributedCache;

    public Id3CachedAuthenticator(
        IId3Authenticator id3Authenticator,
        IDistributedCache distributedCache)
    {
        _id3Authenticator = id3Authenticator;
        _distributedCache = distributedCache;
    }

    public async Task<string> AuthenticateAsync(CancellationToken cancellationToken)
    {
        return await _distributedCache.GetOrCreateStringAsync(
            "Id3:Token",
            ct => _id3Authenticator.AuthenticateAsync(ct),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(55)
            },
            cancellationToken: cancellationToken);
    }
}
