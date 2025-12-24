using Expertus.Creatio.Core.Features.Leads.Queries;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Leads.Handlers;

public class NeedSkipCreateLeadActivityHandler : IRequestHandler<NeedSkipCreateLeadActivityQuery, bool>
{
    private const string CacheKeyPattern = "SkipCreatingLeadActivity:{0}";
    private readonly IDistributedCache _distributedCache;

    public NeedSkipCreateLeadActivityHandler(IDistributedCache distributedCache)
    {
        _distributedCache = distributedCache;
    }

    public async Task<bool> Handle(NeedSkipCreateLeadActivityQuery request, CancellationToken cancellationToken)
    {
        var key = string.Format(CacheKeyPattern, request.LeadId);
        var value = await _distributedCache.GetAsync<bool>(key, cancellationToken: cancellationToken);
        if (value)
        {
            await _distributedCache.RemoveAsync(key, cancellationToken);
        }

        return value;
    }
}
