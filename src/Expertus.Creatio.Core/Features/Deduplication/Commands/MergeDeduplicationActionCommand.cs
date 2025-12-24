using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Deduplication.Commands;

public record MergeDeduplicationActionCommand : IRequest
{
    public List<Guid>? DuplicateRecordIds { get; set; }
    public string? SchemaName { get; set; }
    public int DuplicateGroupId { get; set; }
    public Dictionary<string, string> ResolvedConflicts { get; set; } = null!;
}
