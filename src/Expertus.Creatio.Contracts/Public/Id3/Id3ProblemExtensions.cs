using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Public.Id3;

public class Id3ProblemExtensions : Dictionary<string, object?>
{
    public Id3ProblemExtensions(string errorCode)
    {
        Add(nameof(errorCode), errorCode);
    }
}
