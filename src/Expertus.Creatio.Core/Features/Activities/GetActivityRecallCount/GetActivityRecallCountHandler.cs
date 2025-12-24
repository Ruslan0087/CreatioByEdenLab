using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Activities.GetActivityRecallCount;

public class GetActivityRecallCountHandler : IRequestHandler<GetActivityRecallCountQuery, int>
{
    private readonly IDbContext _dbContext;

    public GetActivityRecallCountHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> Handle(GetActivityRecallCountQuery request, CancellationToken cancellationToken)
    {
        var startDate = request.NextCallDate.Date;
        var endDate = request.NextCallDate.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

        var count = await _dbContext.Activities
            .Where(x => x.OwnerId == request.OwnerId &&
                        !x.BtcIsArchival &&
                        x.BtcActivityKindId == DbConst.Activities.Kinds.Recall &&
                        x.ActivityCategoryId == DbConst.Activities.Categories.Call &&
                        x.StartDate >= startDate &&
                        x.StartDate <= endDate)
            .CountAsync(cancellationToken);

        return count;
    }
}
