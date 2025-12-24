using Expertus.Creatio.Core.Features.Id3.Lots.Models;
using MediatR;

namespace Expertus.Creatio.Core.Features.Id3.Lots.Queries;

public record GetActiveLotsQuery(int Page, int PerPage) : IRequest<GetActiveLotsResult>;
