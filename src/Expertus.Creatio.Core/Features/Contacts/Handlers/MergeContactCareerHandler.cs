using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Contacts.Handlers;

public class MergeContactCareerHandler : IRequestHandler<MergeContactCareerCommand>
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;

    public MergeContactCareerHandler(
        IDbContext dbContext,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
    }

    public async Task<Unit> Handle(MergeContactCareerCommand request, CancellationToken cancellationToken)
    {
        if (!await _dbContext.ContactCareers.AnyAsync(
                x => x.ContactId == request.ContactId &&
                     x.AccountId == request.AccountId,
                cancellationToken))
        {
            _dbContext.ContactCareers.Add(new ContactCareer
            {
                ContactId = request.ContactId,
                AccountId = request.AccountId,
                Primary = true,
                Current = true,
                StartDate = _dateTimeService.UtcNow,
                JobId = await FetchJobIdAsync(request.ContactId, cancellationToken)
            });

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }

    private async Task<Guid?> FetchJobIdAsync(Guid contactId, CancellationToken cancellationToken)
    {
        return await _dbContext.Contacts
            .Where(x => x.Id == contactId)
            .Select(x => x.JobId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
