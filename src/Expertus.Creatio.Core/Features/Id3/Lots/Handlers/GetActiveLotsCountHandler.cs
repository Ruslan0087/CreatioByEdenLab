using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Id3.Lots.Queries;
using Expertus.Creatio.Data;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3.Lots.Handlers;

public class GetActiveLotsCountHandler : IRequestHandler<GetActiveLotsCountQuery, int>
{
    private readonly IDbContext _dbContext;
    private readonly IDateTimeService _dateTimeService;

    public GetActiveLotsCountHandler(
        IDbContext dbContext,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _dateTimeService = dateTimeService;
    }

    public async Task<int> Handle(GetActiveLotsCountQuery request, CancellationToken cancellationToken)
    {
        return await _dbContext.Lots
            .Where(x => x.BtcLotTerm1 <= _dateTimeService.UtcNow && x.BtcLotTerm2 >= _dateTimeService.UtcNow &&
                (x.BtcLotTypeId == DbConst.Lots.Types.BasePrice || x.BtcLotTypeId == DbConst.Lots.Types.PromotionalPrice) &&
                (x.BtcCoolShop || x.BtcSubscribeShop))
            .CountAsync(cancellationToken);
    }
}
