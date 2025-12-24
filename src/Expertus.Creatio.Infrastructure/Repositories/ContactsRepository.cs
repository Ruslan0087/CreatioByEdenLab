using Dapper;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class ContactsRepository : IContactsRepository
{
    private readonly IDbContext _dbContext;

    public ContactsRepository(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> IncrementUserIdAsync(CancellationToken cancellationToken = default)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string sql = """
            
            WITH s AS (
                SELECT "Id"
                FROM "SysSettings"
                WHERE "Code" = @Code
            ),
            ins_val AS (
                INSERT INTO "SysSettingsValue"("SysSettingsId", "IntegerValue")
                SELECT s."Id", 0
                FROM s
                WHERE NOT EXISTS (
                    SELECT 1 FROM "SysSettingsValue" v WHERE v."SysSettingsId" = s."Id"
                )
                RETURNING "SysSettingsId"
            ),
            upd AS (
                UPDATE "SysSettingsValue" v
                SET "IntegerValue" = COALESCE(v."IntegerValue", 0) + 1
                FROM s
                WHERE v."SysSettingsId" = s."Id"
                RETURNING v."IntegerValue"
            )
            SELECT "IntegerValue" FROM upd;
            """;

        var commandDefinition = new CommandDefinition(
            sql,
            new
            {
                Code = "BtcLastUserId"
            },
            cancellationToken: cancellationToken);
        return await dbConnection.QuerySingleAsync<int>(commandDefinition);
    }
}
