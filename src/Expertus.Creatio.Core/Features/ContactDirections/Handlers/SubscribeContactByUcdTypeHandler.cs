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

public class SubscribeContactByUcdTypeHandler : IRequestHandler<SubscribeContactByUcdTypeCommand>
{
    private readonly IDbContext _dbContext;

    public SubscribeContactByUcdTypeHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(SubscribeContactByUcdTypeCommand request, CancellationToken cancellationToken)
    {
        var isSubscribedToEmailNewsletter = await _dbContext.UcdTypes
            .Where(x => x.Id == request.UcdTypeId)
            .Select(x => x.IsSubscribedToEmailNewsletter)
            .FirstOrDefaultAsync(cancellationToken);
        if (!isSubscribedToEmailNewsletter)
        {
            return Unit.Value;
        }

        var directionId = await FetchDirectionIdAsync(request.UcdProductId, cancellationToken);
        if (directionId is null)
        {
            return Unit.Value;
        }

        await SubscribeContactOnDirectionAsync(request.ContactId, directionId.Value, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task<Guid?> FetchDirectionIdAsync(Guid productId, CancellationToken cancellationToken)
    {
        return await _dbContext.Products
            .Where(x => x.Id == productId && x.BtcMainProduct2 != null)
            .Select(x => x.BtcMainProduct2!.BtcGoodsId)
            .FirstOrDefaultAsync(cancellationToken);
    }

    private async Task SubscribeContactOnDirectionAsync(Guid contactId, Guid directionId, CancellationToken cancellationToken)
    {
        var contactDirectionExist = await _dbContext.ContactDirections
            .Where(x => x.ContactId == contactId &&
                x.DirectionId == directionId)
            .AnyAsync(cancellationToken);

        if (!contactDirectionExist)
        {
            _dbContext.ContactDirections.Add(new EdlDirectionInContact
            {
                ContactId = contactId,
                DirectionId = directionId,
                IsSubscribedToEmailNewsletter = true,
                SubscriptionStatusSourceId = DbConst.SubscriptionStatusSources.BusinessProcess
            });
        }
    }
}
