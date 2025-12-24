using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contacts.Handlers;

public class SetContactNoteHandler : IRequestHandler<SetContactNoteCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ILiveUpdatesService _liveUpdatesService;

    public SetContactNoteHandler(
        IDbContext dbContext,
        ILiveUpdatesService liveUpdatesService)
    {
        _dbContext = dbContext;
        _liveUpdatesService = liveUpdatesService;
    }

    public async Task<Unit> Handle(SetContactNoteCommand request, CancellationToken cancellationToken)
    {
        var contact = await _dbContext.Contacts.FindAsync(request.ContactId, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException("Contact", request.ContactId);
        }

        contact.BtcContactNote = request.ContactNote;

        await _dbContext.SaveChangesAsync(cancellationToken);
        await _liveUpdatesService.Send("BtcLeadEventsNoteChange", request.ContactNote ?? string.Empty, cancellationToken);

        return Unit.Value;
    }
}
