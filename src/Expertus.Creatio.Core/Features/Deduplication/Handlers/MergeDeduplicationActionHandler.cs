using Expertus.Creatio.Abstractions.Compability;
using Expertus.Creatio.Core.Features.Deduplication.Commands;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Deduplication.Handlers;

public class MergeDeduplicationActionHandler : IRequestHandler<MergeDeduplicationActionCommand>
{
    private readonly IDeduplicationActionHelperFactory _deduplicationActionHelperFactory;
    private readonly ISessionDistributedCache _sessionDistributedCache;
    private const string CachePrefix = "MergeDuplicaionOperation";

    public MergeDeduplicationActionHandler(
        IDeduplicationActionHelperFactory deduplicationActionHelperFactory,
        ISessionDistributedCache sessionDistributedCache)
    {
        _deduplicationActionHelperFactory = deduplicationActionHelperFactory;
        _sessionDistributedCache = sessionDistributedCache;
    }

    public async Task<Unit> Handle(MergeDeduplicationActionCommand request, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(request.SchemaName) && request.DuplicateRecordIds != null &&
            request.DuplicateGroupId != 0 && request.DuplicateRecordIds.Any())
        {
            try
            {
                await _sessionDistributedCache.SetAsync(
                    CachePrefix,
                    request.DuplicateRecordIds,
                    cancellationToken: cancellationToken);
                var actionHelper = _deduplicationActionHelperFactory.Create(request.SchemaName!);
                actionHelper.BeginMerge(request.DuplicateGroupId, request.DuplicateRecordIds, request.ResolvedConflicts);
            }
            finally
            {
                await _sessionDistributedCache.RemoveAsync(CachePrefix, cancellationToken);
            }
        }

        return Unit.Value;
    }
}
