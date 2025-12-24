using Dapper;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Expertus.Creatio.Infrastructure.Repositories;

public class PrintFormSettingsRepository : IPrintFormSettingsRepository
{
    private readonly ExpertusDbContext _dbContext;

    public PrintFormSettingsRepository(
        ExpertusDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<PrintFormSettingRule>> GetDefaultOrderRulesAsync(Guid orderId, Guid printFormId)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string query = """
            SELECT r.* FROM print_form_setting_rules r
            LEFT JOIN print_form_settings s ON r."PrintFormSettingId" = s."Id"
            WHERE s."SysModuleReportId" = @printFormId
                AND r."IsBudgetary" = FALSE
                AND NOT EXISTS(
                    SELECT NULL FROM order_print_form_setting_values o
                    WHERE o."OrderId" = @orderId AND o."PrintFormSettingId" = s."Id"
                        AND o."SysModuleReportId" = @printFormId
                )
        """;
        return await dbConnection.QueryAsync<PrintFormSettingRule>(query, new { orderId, printFormId });
    }

    public async Task<bool> IsOrderValuesChangedAsync(Guid orderId, Guid printFormId, bool isBudgetary)
    {
        using var dbConnection = await _dbContext.Database.GetDbConnectionAsync();
        const string query = """
            WITH changedValues AS (
                SELECT
                    r."PrintFormSettingId",
                    r."BooleanDefaultValue" AS "BooleanValue",
                    r."LookupDefaultValue" AS "GuidValue"
                FROM print_form_setting_rules r
                LEFT JOIN print_form_settings s ON r."PrintFormSettingId" = s."Id"
                WHERE r."IsBudgetary" = @isBudgetary
                    AND s."SysModuleReportId" = @printFormId
                EXCEPT
                SELECT
                    o."PrintFormSettingId",
                    o."BooleanValue",
                    o."GuidValue"
                FROM order_print_form_setting_values o
                WHERE o."OrderId" = @orderId
                    AND o."SysModuleReportId" = @printFormId
            )
            SELECT count(*) FROM changedValues
        """;
        var count = await dbConnection.ExecuteScalarAsync<int>(query, new { orderId, printFormId, isBudgetary });
        return count > 0;
    }
}
