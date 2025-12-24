using Dapper;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;
public class STLogRepository : ISTLogRepository
{
    private readonly IDbContext _dbContext;

    public STLogRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> DeleteOldRecordsAsync(DateTime createdOn, CancellationToken cancellationToken)
    {
        const string query = """
            DELETE FROM
                "BtcLogST"
            WHERE
                "CreatedOn" < @createdOn
            """;
        var commandDefinition = new CommandDefinition(
            query,
            new { createdOn },
            commandTimeout: 300,
            cancellationToken: cancellationToken);
        using var connection = await _dbContext.Database.GetDbConnectionAsync();
        return await connection.ExecuteAsync(commandDefinition);
    }
}
