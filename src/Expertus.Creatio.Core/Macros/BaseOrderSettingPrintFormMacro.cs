using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Macros;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros;

public abstract class BaseOrderSettingPrintFormMacro : IMacros
{
    private readonly IDbContext _dbContext;
    private readonly ILogger<BaseOrderSettingPrintFormMacro> _logger;

    protected BaseOrderSettingPrintFormMacro(
        IDbContext dbContext,
        ILogger<BaseOrderSettingPrintFormMacro> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public virtual async Task<string> GetValueAsync(object value, string[] arguments)
    {
        try
        {
            return await GetValueInternalAsync(new Guid((string)value), arguments);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "An error occurred while executing the {@MacroName} macro", GetType().Name);
            return string.Empty;
        }
    }

    protected abstract Task<string> GetValueInternalAsync(Guid recordId, string[] arguments);

    protected async Task<T?> GetSettingValueAsync<T>(Guid moduleReportId, Guid orderId, Guid settingsId)
    {
        var orderPrintFormSettingValue = await _dbContext.OrderPrintFormSettingValues
            .AsNoTracking()
            .Where(x => x.OrderId == orderId &&
                x.SysModuleReportId == moduleReportId &&
                x.PrintFormSettingId == settingsId)
            .FirstOrDefaultAsync();

        if (orderPrintFormSettingValue is null)
        {
            throw new BusinessException($"Printing form setting {settingsId} value not found for order {orderId}");
        }

        return typeof(T) switch
        {
            { } t when t == typeof(bool) => (T)(object)orderPrintFormSettingValue.BooleanValue,
            { } t when t == typeof(Guid) || t == typeof(Guid?) => (T)(object)orderPrintFormSettingValue.GuidValue!,
            { } t when t == typeof(DateTime) || t == typeof(DateTime?) => (T)(object)orderPrintFormSettingValue.DateValue!,
            _ => throw new ArgumentException($"Unsupported type: {typeof(T).FullName}", nameof(T))
        };
    }
}
