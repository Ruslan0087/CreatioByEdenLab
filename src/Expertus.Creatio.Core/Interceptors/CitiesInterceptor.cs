using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Core.Features.Cities.Queries;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class CitiesInterceptor : BaseEntityInterceptor<City>
{
    private readonly IMediator _mediator;

    public CitiesInterceptor(IMediator mediator)
    {
        _mediator = mediator;
    }

    public override async ValueTask BeforeInsertAsync(City entity)
    {
        if (!string.IsNullOrWhiteSpace(entity.BtcCode))
        {
            return;
        }

        var citiesInRegionCount = await _mediator.Send(new GetCityRegionCountQuery(entity.Id, entity.RegionId));
        entity.SetCode(citiesInRegionCount);
    }
}
