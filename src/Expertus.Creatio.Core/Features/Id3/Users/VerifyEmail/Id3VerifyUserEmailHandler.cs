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

namespace Expertus.Creatio.Core.Features.Id3.Users.VerifyEmail;

public class Id3VerifyUserEmailHandler : IRequestHandler<Id3VerifyUserEmailCommand>
{
    private readonly IDbContext _dbContext;

    public Id3VerifyUserEmailHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(Id3VerifyUserEmailCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts
            .FirstOrDefaultAsync(x => x.BtcBitrixId == request.UserId, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        contact.VerifyEmail();

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
