using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Id3.Users.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Id3.Users.Handlers;

public class UpdateId3EmailHandler : IRequestHandler<UpdateId3EmailCommand>
{
    private readonly IDbContext _dbContext;

    public UpdateId3EmailHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(UpdateId3EmailCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts.FirstOrDefaultAsync(x => x.BtcBitrixId == request.UserId, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), Guid.Empty);
        }

        if (contact.TypeId == DbConst.Contacts.Types.Employee)
        {
            return Unit.Value;
        }

        if (contact.Email != request.Email)
        {
            throw new BusinessException("Email is not primary in contact", Id3Constants.ErrorCodes.EmailNotPrimary);
        }

        var emailExists = await _dbContext.Contacts
            .Where(x => x.Email == request.EmailNew)
            .AnyAsync(cancellationToken);
        if (emailExists)
        {
            throw new BusinessException("New email already used in another contact", Id3Constants.ErrorCodes.EmailNewUnavailable);
        }

        contact.BtcEmailVerification = request.EmailNew;
        contact.BtcLinkChangeEmail = request.EmailChangeLink;
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
