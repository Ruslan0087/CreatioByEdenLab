using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.ContactDirections.Handlers;

public class SubscribeContactByOrderProductHandler : IRequestHandler<SubscribeContactByOrderProductCommand>
{
    private readonly IDbContext _dbContext;

    public SubscribeContactByOrderProductHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(SubscribeContactByOrderProductCommand request, CancellationToken cancellationToken)
    {
        var directionId = await FetchDirectionIdAsync(request.ProductId, cancellationToken);
        if (directionId is null)
        {
            return Unit.Value;
        }

        var contactDirectionExist = await _dbContext.ContactDirections
            .Where(x => x.ContactId == request.ContactId &&
                x.DirectionId == directionId)
            .AnyAsync(cancellationToken);

        if (!contactDirectionExist)
        {
            _dbContext.ContactDirections.Add(new EdlDirectionInContact
            {
                ContactId = request.ContactId,
                DirectionId = directionId,
                IsSubscribedToEmailNewsletter = true,
                SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.BusinessProcess
            });
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }

    private async Task<Guid?> FetchDirectionIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .Where(x => x.Id == productId)
            .Select(x => x.BtcLeadProduct!.BtcMainProduct2!.BtcGoodsId!)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
