using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IJobsRepository
{
    Task ActivateRecordAsync(Guid id, CancellationToken cancellationToken = default);
}
