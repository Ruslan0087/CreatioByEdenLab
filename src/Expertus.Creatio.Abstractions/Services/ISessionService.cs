using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface ISessionService
{
    Task ExpireAsync(string sessionId, CancellationToken cancellationToken = default);

    Task ExpireAsync(IEnumerable<string> sessionIds, CancellationToken cancellationToken = default);

    Task ExpireAllAsync(CancellationToken cancellationToken = default);
}
