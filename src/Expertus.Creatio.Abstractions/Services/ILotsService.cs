using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Services;

public interface ILotsService
{
    Task GrantLotsRightsAsync(DateTime startDate, CancellationToken cancellationToken = default);

    Task RevokeLotsRightsAsync(DateTime endDate, CancellationToken cancellationToken = default);
}
