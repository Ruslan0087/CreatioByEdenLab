using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3;

public class Id3UserLocker : IAsyncDisposable
{
    private readonly IDistributedCache _distributedCache;
    private readonly string _lockKey;

    public Id3UserLocker(
        IDistributedCache distributedCache,
        string lockKey)
    {
        _distributedCache = distributedCache;
        _lockKey = lockKey;
    }

    public async Task<Id3UserLocker> LockAsync(CancellationToken cancellationToken)
    {
        await _distributedCache.SetStringAsync(_lockKey, bool.TrueString, cancellationToken);
        return this;
    }

    public async ValueTask DisposeAsync()
    {
        await _distributedCache.RemoveAsync(_lockKey);
    }
}
