using MediatR;

namespace Expertus.Creatio.Core.Features.Products.Commands;

public record GenerateProductOnlineStoreCodeCommand : IRequest<int>;
