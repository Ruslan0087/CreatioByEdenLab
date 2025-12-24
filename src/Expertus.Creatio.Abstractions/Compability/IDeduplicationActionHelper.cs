using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Abstractions.Compability;

public interface IDeduplicationActionHelper
{
    void BeginSearch();

    void BeginMerge(int groupId, List<Guid> duplicateRecordIds, Dictionary<string, string> resolvedConflicts);
}
