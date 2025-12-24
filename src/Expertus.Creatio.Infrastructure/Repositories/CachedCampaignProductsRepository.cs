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

public class CachedCampaignProductsRepository : ICampaignProductsRepository
{
    private readonly ExpertusDbContext _dbContext;
    private readonly IDistributedCache _distributedCache;
    private const string CachePrefix = "BtcProductsInCampania";

    public CachedCampaignProductsRepository(
        ExpertusDbContext dbContext,
        IDistributedCache distributedCache)
    {
        _dbContext = dbContext;
        _distributedCache = distributedCache;
    }

    public async Task<IEnumerable<BtcProductsInCampania>> GetByProductIdAsync(Guid productId)
    {
        var cachedData = await GetOrCreateAsync();
        return cachedData.Where(x => x.BtcProductId == productId);
    }

    private async Task<IEnumerable<BtcProductsInCampania>> GetOrCreateAsync()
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

    private async Task<IEnumerable<BtcProductsInCampania>> GetFromDbAsync(CancellationToken cancellationToken)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql = """
            SELECT pic.* FROM "BtcProductsInCampania" pic
            LEFT OUTER JOIN "BtcMcferCampaign" c ON c."Id" = pic."BtcBtcMcferCampaignId"
            WHERE c."BtcCampaniaStageId" = @stageId
        """;
        var commandDefinition = new CommandDefinition(
            sql,
            new
            {
                stageId = DbConst.Campaigns.Stages.Active
            },
            cancellationToken: cancellationToken);
        return await dbConnection.QueryAsync<BtcProductsInCampania>(commandDefinition);
    }
}
