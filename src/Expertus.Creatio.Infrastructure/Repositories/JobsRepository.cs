using Dapper;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class JobsRepository(
        IDbContext dbContext,
        IDateTimeService dateTimeService,
        IUserContext userContext)
    : IJobsRepository
{
    public async Task ActivateRecordAsync(Guid id, CancellationToken cancellationToken = default)
    {
        const string sql =
            """
            UPDATE
                "Job"
            SET
                "RecordInactive" = @inactive,
                "ModifiedOn" = @modifiedOn,
                "ModifiedById" = @modifiedById
            WHERE
                "Id" = @id
                AND "RecordInactive" != @inactive
            """;
        using var dbConnection = await dbContext.Database.GetDbConnectionAsync();
        var commandDefinition = new CommandDefinition(
            sql,
            new
            {
                id,
                inactive = false,
                modifiedOn = dateTimeService.UtcNow,
                modifiedById = userContext.CurrentUser.Id
            },
            cancellationToken: cancellationToken);
        await dbConnection.ExecuteAsync(commandDefinition);
    }
}
