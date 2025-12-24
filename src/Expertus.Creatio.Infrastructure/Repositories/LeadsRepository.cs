using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using System;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class LeadsRepository : ILeadsRepository
{
    private readonly IDbContext _dbContext;
    private readonly IUserContext _userContext;

    public LeadsRepository(
        IDbContext dbContext,
        IUserContext userContext)
    {
        _dbContext = dbContext;
        _userContext = userContext;
    }

    public async Task ArchiveAsync(DateTime limitDate)
    {
        const string query = """
            UPDATE
                "Lead"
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

    public async Task UpdateLeadNameAsync(Guid leadId)
    {
        const string query = """
             UPDATE
                 "Lead"
             SET
                 "LeadName" =
                     SUBSTRING(CONCAT_WS(' / ',
                        NULLIF(COALESCE(tlcz."Name", t."Name"), ''),
                        NULLIF(CONCAT_WS(', ',
                            COALESCE(NULLIF(l."Contact", ''), NULLIF(c."Name", '')),
                            COALESCE(NULLIF(l."Account", ''), NULLIF(a."Name", ''))
                        ), '')
                     ), 1, 500)
             FROM "Lead" l
             LEFT JOIN "Contact" c ON l."QualifiedContactId" = c."Id"
             LEFT JOIN "Account" a ON l."QualifiedAccountId" = a."Id"
             LEFT JOIN "LeadType" t ON l."LeadTypeId" = t."Id"
             LEFT JOIN "SysLeadTypeLcz" tlcz ON t."Id" = tlcz."RecordId" AND tlcz."SysCultureId" = @cultureId
             WHERE
                 "Lead"."Id" = l."Id" AND l."Id" = @id
        """;
        var parameters = new
        {
            id = leadId,
            cultureId = _userContext.CurrentUser.SysCultureId
        };
        await _dbContext.Database.ExecuteSqlRawAsync(query, parameters);
    }
}
