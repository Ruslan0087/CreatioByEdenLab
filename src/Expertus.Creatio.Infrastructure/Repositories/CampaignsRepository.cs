using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Infrastructure.Persistence;
using System;
using System.Threading;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class CampaignsRepository : ICampaignsRepository
{
    private readonly ExpertusDbContext _dbContext;

    public CampaignsRepository(
        ExpertusDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<Guid>> GetCampaignManagerIdsByPrescriptIdAsync(Guid prescriptId, CancellationToken cancellationToken = default)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string query = """
            SELECT DISTINCT au."Id"
            FROM "SysAdminUnit" au
            LEFT JOIN "Contact" c ON au."ContactId" = c."Id"
            LEFT JOIN "BtcManagersInCampania" mic ON c."Id" = mic."BtcManagerInCampaniaId"
            LEFT JOIN "BtcPrescriptInCampania" pic ON mic."BtcBtcMcferCampaignId" = pic."BtcBtcMcferCampaignId"
            LEFT JOIN "Contact" с_head ON au."ContactId" = с_head."BtcSalesGroupHeadId"
            LEFT JOIN "BtcManagersInCampania" mic_head ON с_head."Id" = mic_head."BtcManagerInCampaniaId"
            LEFT JOIN "BtcPrescriptInCampania" pic_head ON mic_head."BtcBtcMcferCampaignId" = pic_head."BtcBtcMcferCampaignId"
            WHERE pic."BtcPrescriptId" = @prescriptId
               OR pic_head."BtcPrescriptId" = @prescriptId;
        """;
        return await dbConnection.QueryAsync<Guid>(query, new { prescriptId });
    }
}
