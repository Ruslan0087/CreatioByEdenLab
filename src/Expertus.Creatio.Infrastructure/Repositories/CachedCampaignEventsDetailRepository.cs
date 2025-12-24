using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Infrastructure.Persistence;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class CachedCampaignEventsDetailRepository : ICampaignEventsDetailRepository
{
    private readonly ExpertusDbContext _dbContext;
    private readonly IDistributedCache _distributedCache;
    private const string CachePrefix = "BtcCampaniaEventsDetail";

    public CachedCampaignEventsDetailRepository(
        ExpertusDbContext dbContext,
        IDistributedCache distributedCache)
    {
        _dbContext = dbContext;
        _distributedCache = distributedCache;
    }

    public async Task<IEnumerable<BtcCampaniaEventsDetail>> GetByEventIdAsync(Guid eventId)
    {
        var cachedData = await GetOrCreateAsync();
        return cachedData.Where(x => x.BtcCampaniaEventId == eventId);
    }

    private async Task<IEnumerable<BtcCampaniaEventsDetail>> GetOrCreateAsync()
    {
        var cachedOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30)
        };
        return await _distributedCache.GetOrCreateAsync(
            CachePrefix,
            async token => await GetFromDbAsync(token),
            options: cachedOptions);
    }

    private async Task<IEnumerable<BtcCampaniaEventsDetail>> GetFromDbAsync(CancellationToken cancellationToken)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql = """
            SELECT ce.* FROM "BtcCampaniaEventsDetail" ce
            LEFT OUTER JOIN "BtcMcferCampaign" c ON ce."BtcBtcMcferCampaignId" = c."Id"
            WHERE c."BtcCampaniaStageId" = @stageId
        """;
        var commandDefinition = new CommandDefinition(
            sql,
            new
            {
                stageId = DbConst.Campaigns.Stages.Active
            },
            cancellationToken: cancellationToken);
        return await dbConnection.QueryAsync<BtcCampaniaEventsDetail>(commandDefinition);
    }
}
