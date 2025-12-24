using Dapper;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class ErrorQueue1CRepository : IErrorQueue1CRepository
{
    private readonly IDbContext _dbContext;

    public ErrorQueue1CRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> DeleteOldRecordsAsync(DateTime createdOn, int chunkSize, CancellationToken cancellationToken)
    {
        const string query = """
            WITH chunked_table AS (
                SELECT
                    "Id"
                FROM
                    "BtcErrorQueue1C"
                WHERE
                    "CreatedOn" < @createdOn
                LIMIT
                    @chunkSize
            )
            DELETE FROM
                "BtcErrorQueue1C"
            WHERE
                EXISTS(
                    SELECT
                        NULL
                    FROM
                        chunked_table
                    WHERE
                        chunked_table."Id" = "BtcErrorQueue1C"."Id"
                );
            """;
        var commandDefinition = new CommandDefinition(
            query,
            new { createdOn, chunkSize },
            cancellationToken: cancellationToken);
        using var connection = await _dbContext.Database.GetDbConnectionAsync();
        return await connection.ExecuteAsync(commandDefinition);
    }
}
