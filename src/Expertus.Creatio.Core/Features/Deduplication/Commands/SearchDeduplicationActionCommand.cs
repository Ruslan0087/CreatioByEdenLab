using MediatR;

namespace Expertus.Creatio.Core.Features.Deduplication.Commands;

public record SearchDeduplicationActionCommand(string? SchemaName) : IRequest;
