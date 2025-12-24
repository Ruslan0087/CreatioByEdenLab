using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class EmailCampaignAudienceRepository : IEmailCampaignAudienceRepository
{
    private readonly ExpertusDbContext _dbContext;

    public EmailCampaignAudienceRepository(
        ExpertusDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task UpdateStatusAsync(Guid id, string? status, DateTime? updateDate)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql =
            """
               UPDATE public."EdlEmailCampaignAudience"
               SET "Status" = @status, "StatusUpdateDate" = @updateDate
               WHERE "Id" = @id
            """;
        await dbConnection.ExecuteAsync(sql, new
        {
            id,
            status,
            updateDate
        });
    }
}
