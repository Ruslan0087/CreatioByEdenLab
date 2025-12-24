using MediatR;

namespace Expertus.Creatio.Core.Features.Lots.Commands;

public record GenerateLotOnlineStoreCodeCommand : IRequest<int>;
