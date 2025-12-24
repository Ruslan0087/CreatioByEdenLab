using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Caching.Distributed;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class SessionService : ISessionService
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;
    private readonly IDistributedCache _distributedCache;
    private const string ExpirationSessionPrefix = "expiration:session";

    public SessionService(
        IDbContext dbContext,
        IDateTimeService dateTimeService,
        IDistributedCache distributedCache)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
        _distributedCache = distributedCache;
    }

    public async Task ExpireAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        await ExpireAsync(new[] { sessionId }, cancellationToken);
    }

    public async Task ExpireAsync(IEnumerable<string> sessionIds, CancellationToken cancellationToken = default)
    {
        var sessionList = sessionIds.ToList();
        await ExpireDbSessionsAsync(sessionList, cancellationToken);
        await ExpireRedisSessionsAsync(sessionList, cancellationToken);
    }

    public async Task ExpireAllAsync(CancellationToken cancellationToken = default)
    {
        await ExpireAsync(Enumerable.Empty<string>(), cancellationToken);
    }

    private async Task ExpireRedisSessionsAsync(List<string> sessionIds, CancellationToken cancellationToken = default)
    {
        foreach (var sessionId in sessionIds)
        {
            await _distributedCache.RemoveAsync($"{ExpirationSessionPrefix}:{sessionId}", cancellationToken);
        }
    }

    private async Task ExpireDbSessionsAsync(List<string> sessionIds, CancellationToken cancellationToken = default)
    {
        var sessions = await FetchSessionsAsync(sessionIds, cancellationToken);
        foreach (var session in sessions)
        {
            session.SessionEndDate = _dateTimeService.UserTime;
            session.SessionEndMethod = 3;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<IEnumerable<SysUserSession>> FetchSessionsAsync(List<string> sessionIds, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.SysUserSessions.Where(x => x.SessionEndDate == null);
        if (sessionIds.Count > 0)
        {
            query = _dbContext.SysUserSessions.Where(x => sessionIds.Contains(x.SessionId!));
        }

        return await query.ToListAsync(cancellationToken);
    }
}
