using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Data.Campaigns;
using Expertus.Creatio.Infrastructure.Persistence;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class CachedCampaignEventsLookupRepository : ICampaignEventsLookupRepository
{
    private readonly ExpertusDbContext _dbContext;
    private readonly IDistributedCache _distributedCache;
    private const string CachePrefix = "BtcCampaniaEventLooks";

    public CachedCampaignEventsLookupRepository(
        ExpertusDbContext dbContext,
        IDistributedCache distributedCache)
    {
        _dbContext = dbContext;
        _distributedCache = distributedCache;
    }

    public async Task<CampaignEventDto?> GetByIdAsync(Guid id)
    {
        var cachedOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(6)
        };
        var cachedData = await _distributedCache.GetOrCreateAsync(
            CachePrefix,
            async token => await GetFromDbAsync(token),
            options: cachedOptions);
        return cachedData.FirstOrDefault(x => x.Id == id);
    }

    private async Task<IEnumerable<CampaignEventDto>> GetFromDbAsync(CancellationToken cancellationToken)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql = """
                           SELECT * FROM public."BtcCampaniaEventLook"
                           """;
        return await dbConnection.QueryAsync<CampaignEventDto>(sql, cancellationToken);
    }
}
