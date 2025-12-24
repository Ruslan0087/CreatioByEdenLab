using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Leads.Commands;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Leads.Handlers;

public class CloseDisqualifiedLeadActivitiesHandler : IRequestHandler<CloseDisqualifiedLeadActivitiesCommand>
{
    private readonly IDbContext _dbContext;

    public CloseDisqualifiedLeadActivitiesHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(CloseDisqualifiedLeadActivitiesCommand request, CancellationToken cancellationToken)
    {
        var activities = await _dbContext.Activities
            .Where(x => x.LeadId == request.LeadId &&
                x.BtcCallResultId == null && x.BtcResultTypeId == null)
            .ToListAsync(cancellationToken);
        foreach (var activity in activities)
        {
            activity.BtcCallResultId = DbConst.Activities.Calls.Results.LeadDisqualification;
            activity.BtcResultTypeId = DbConst.Activities.Calls.Results.Types.ClosedBySystem;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
