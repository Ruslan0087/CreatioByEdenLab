using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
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

public class SubscribeContactByLeadProductHandler : IRequestHandler<SubscribeContactByLeadCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IProductsRepository _productsRepository;

    public SubscribeContactByLeadProductHandler(
        IDbContext dbContext,
        IProductsRepository productsRepository)
    {
        _dbContext = dbContext;
        _productsRepository = productsRepository;
    }

    public async Task<Unit> Handle(SubscribeContactByLeadCommand request, CancellationToken cancellationToken)
    {
        var directionId = await _productsRepository.GetProductDirectionIdAsync(request.LeadProductId);
        if (directionId is null)
        {
            return Unit.Value;
        }

        await SubscribeContactOnDirectionAsync(request.ContactId, directionId.Value, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    private async Task SubscribeContactOnDirectionAsync(
        Guid contactId,
        Guid directionId,
        CancellationToken cancellationToken)
    {
        var isDirectionExists = await _dbContext.ContactDirections.AnyAsync(
            x => x.ContactId == contactId && x.DirectionId == directionId,
            cancellationToken: cancellationToken);
        if (!isDirectionExists)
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
