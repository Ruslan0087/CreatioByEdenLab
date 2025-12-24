using Edenlab.Creatio.Abstractions.Macros;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Macros.PeriodicalsPurchaseContract;

[Macros("PeriodicalsPurchaseCorrespondStateClassifier")]
public sealed class PeriodicalsPurchaseCorrespondStateClassifierMacro : IMacros
{
    private readonly IDbContext _dbContext;

    public PeriodicalsPurchaseCorrespondStateClassifierMacro(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<string> GetValueAsync(object value, string[] arguments)
    {
        var orderId = new Guid((string)value);
        var printFormSettings = await FetchPrintFormSettingsAsync(orderId);
        if (!printFormSettings.Any(x => x.BooleanValue))
        {
            return string.Empty;
        }

        var stringBuilder = new StringBuilder(", які відповідають наступним кодам ДК 021:2015: ");
        AppendText(printFormSettings, stringBuilder);

        return stringBuilder.ToString();
    }

    private static void AppendText(
        ICollection<OrderPrintFormSettingValue> printFormSettings,
        StringBuilder stringBuilder)
    {
        var list = new List<string>();
        if (printFormSettings.Any(x =>
                x.PrintFormSettingId == DbConst.PrintFormSettings.PeriodicalsPurchaseContract.PressVisible &&
                x.BooleanValue))
        {
            list.Add("22200000-2 Газети, періодичні спеціалізовані та інші періодичні видання і журнали");
        }

        if (printFormSettings.Any(x =>
                x.PrintFormSettingId == DbConst.PrintFormSettings.PeriodicalsPurchaseContract.NewspapersVisible &&
                x.BooleanValue))
        {
            list.Add("22210000-5 Газети");
        }

        if (printFormSettings.Any(x =>
                x.PrintFormSettingId == DbConst.PrintFormSettings.PeriodicalsPurchaseContract.PeriodicalsVisible &&
                x.BooleanValue))
        {
            list.Add("22212000-9 Періодичні видання");
        }

        if (printFormSettings.Any(x =>
                x.PrintFormSettingId == DbConst.PrintFormSettings.PeriodicalsPurchaseContract.MagazinesVisible &&
                x.BooleanValue))
        {
            list.Add("22213000-6 Журнали");
        }

        for (var index = 0; index < list.Count; index++)
        {
            var value = list[index];
            stringBuilder.Append(value);
            if (index != list.Count - 1)
            {
                stringBuilder.Append("; ");
            }
        }
    }

    private async Task<ICollection<OrderPrintFormSettingValue>> FetchPrintFormSettingsAsync(
        Guid orderId)
    {
        return await _dbContext.OrderPrintFormSettingValues
            .AsNoTracking()
            .Where(x =>
                x.OrderId == orderId &&
                x.SysModuleReportId == DbConst.SysModuleReports.PeriodicalsPurchaseContract &&
                new[]
                {
                    DbConst.PrintFormSettings.PeriodicalsPurchaseContract.MagazinesVisible,
                    DbConst.PrintFormSettings.PeriodicalsPurchaseContract.PeriodicalsVisible,
                    DbConst.PrintFormSettings.PeriodicalsPurchaseContract.NewspapersVisible,
                    DbConst.PrintFormSettings.PeriodicalsPurchaseContract.PressVisible
                }.Contains(x.PrintFormSettingId))
            .Select(x => new OrderPrintFormSettingValue
            {
                PrintFormSettingId = x.PrintFormSettingId,
                BooleanValue = x.BooleanValue
            })
            .ToListAsync();
    }
}
