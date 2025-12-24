using Expertus.Creatio.Data.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IPrintFormSettingsRepository
{
    Task<IEnumerable<PrintFormSettingRule>> GetDefaultOrderRulesAsync(Guid orderId, Guid printFormId);

    Task<bool> IsOrderValuesChangedAsync(Guid orderId, Guid printFormId, bool isBudgetary);
}
