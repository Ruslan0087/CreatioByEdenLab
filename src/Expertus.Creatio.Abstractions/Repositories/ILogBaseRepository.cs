using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ILogBaseRepository
{
    Task<int> DeleteOldRecordsAsync(DateTime createdOn, CancellationToken cancellationToken);
}
