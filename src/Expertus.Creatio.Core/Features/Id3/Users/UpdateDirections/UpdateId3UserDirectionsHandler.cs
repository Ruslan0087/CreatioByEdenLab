using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Id3.Users.UpdateDirections;

public class UpdateId3UserDirectionsHandler : IRequestHandler<UpdateId3UserDirectionsCommand>
{
    private readonly IDbContext _dbContext;

    public UpdateId3UserDirectionsHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(UpdateId3UserDirectionsCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts
            .Include(x => x.ContactDirections)
            .Where(x => x.BtcBitrixId == request.UserId)
            .FirstOrDefaultAsync(cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        contact.UpdateId3Directions(request.UserDirections);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
