using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Contacts.Handlers;

public class UpdateContactsJobHandler(
        IDbContext dbContext,
        IJobsRepository jobsRepository)
    : IRequestHandler<UpdateContactsJobCommand>
{
    public async Task<Unit> Handle(UpdateContactsJobCommand request, CancellationToken cancellationToken)
    {
        var oldJob = await dbContext.Jobs.FindAsync(request.CurrentPositionId, cancellationToken);
        dbContext.Jobs.Remove(oldJob!);

        await jobsRepository.ActivateRecordAsync(request.NewPositionId, cancellationToken);

        var contacts = await dbContext.Contacts
            .Where(x => x.JobId == request.CurrentPositionId)
            .ToListAsync(cancellationToken);
        foreach (var contact in contacts)
        {
            contact.JobId = request.NewPositionId;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
