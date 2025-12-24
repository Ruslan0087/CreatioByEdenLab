using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface ISTLogRepository
{
    Task<int> DeleteOldRecordsAsync(DateTime createdOn, CancellationToken cancellationToken);
}
