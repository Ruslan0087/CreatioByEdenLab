using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.ContactDirections.Handlers;

public class SubscribeContactByJobHandler : IRequestHandler<SubscribeContactByJobCommand>
{
    private readonly IDbContext _dbContext;

    public SubscribeContactByJobHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(SubscribeContactByJobCommand request, CancellationToken cancellationToken)
    {
        var contactDirections =
            await _dbContext.ContactDirections
                .Where(x => x.ContactId == request.ContactId)
                .Select(x => x.DirectionId)
                .ToListAsync(cancellationToken);

        foreach (var directionId in await FetchDirectionsIdsAsync(request.JobId, cancellationToken))
        {
            var contactDirectionExist = contactDirections?.Find(x => x == directionId) is not null;
            if (!contactDirectionExist)
            {
                _dbContext.ContactDirections.Add(new EdlDirectionInContact
                {
                    ContactId = request.ContactId,
                    DirectionId = directionId,
                    IsSubscribedToEmailNewsletter = true,
                    SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.BusinessProcess
                });
            }
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task<List<Guid?>> FetchDirectionsIdsAsync(
        Guid jobId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.JobDirections
            .Where(x => x.JobId == jobId)
            .Select(x => x.DirectionId)
            .ToListAsync(cancellationToken);
    }
}
