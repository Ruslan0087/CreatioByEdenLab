using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class ActivitiesRepository : IActivitiesRepository
{
    private readonly IDbContext _dbContext;

    public ActivitiesRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task ArchiveAsync(DateTime limitDate)
    {
        const string query = """
            UPDATE
                "Activity"
            SET
                "RecordInactive" = @recordInactive,
                "BtcIsArchival" = @isArchival
            WHERE
                "CreatedOn" <= @limitDate
            AND
                "RecordInactive" != @recordInactive
            AND
                "BtcIsArchival" != @isArchival;
            """;
        var parameters = new
        {
            recordInactive = true,
            isArchival = true,
            limitDate
        };
        await _dbContext.Database.ExecuteSqlRawAsync(query, parameters);
    }
}
