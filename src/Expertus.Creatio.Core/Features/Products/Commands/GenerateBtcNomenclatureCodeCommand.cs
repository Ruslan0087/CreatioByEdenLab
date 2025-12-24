using MediatR;

namespace Expertus.Creatio.Core.Features.Products.Commands;

public record GenerateBtcNomenclatureCodeCommand(string? BtcNomenclatureCode) : IRequest<string>;
