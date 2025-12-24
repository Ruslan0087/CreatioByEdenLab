using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Cities.Queries;

public record GetCityRegionCountQuery(Guid NewCityId, Guid? RegionId) : IRequest<int>;
