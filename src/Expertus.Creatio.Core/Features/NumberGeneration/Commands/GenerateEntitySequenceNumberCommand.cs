using MediatR;

namespace Expertus.Creatio.Core.Features.NumberGeneration.Commands;

public record GenerateEntitySequenceNumberCommand(string SequenceName) : IRequest<int>;
