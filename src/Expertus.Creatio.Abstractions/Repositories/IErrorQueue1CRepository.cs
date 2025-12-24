using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Abstractions.Repositories;

public interface IErrorQueue1CRepository
{
    Task<int> DeleteOldRecordsAsync(DateTime createdOn, int chunkSize, CancellationToken cancellationToken);
}
