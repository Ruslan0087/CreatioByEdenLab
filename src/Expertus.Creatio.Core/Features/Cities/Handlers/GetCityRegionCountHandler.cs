using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Cities.Queries;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Cities.Handlers;

public class GetCityRegionCountHandler : IRequestHandler<GetCityRegionCountQuery, int>
{
    private readonly IDbContext _dbContext;

    public GetCityRegionCountHandler(IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> Handle(GetCityRegionCountQuery request, CancellationToken cancellationToken)
    {
        var count = await _dbContext.Cities
            .Where(x => x.Id != request.NewCityId && x.RegionId == request.RegionId)
            .CountAsync(cancellationToken);
        return count;
    }
}
