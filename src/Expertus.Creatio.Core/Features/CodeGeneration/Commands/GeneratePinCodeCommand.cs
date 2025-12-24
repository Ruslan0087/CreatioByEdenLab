using MediatR;

namespace Expertus.Creatio.Core.Features.CodeGeneration.Commands;

public record GeneratePinCodeCommand : IRequest<string>;
