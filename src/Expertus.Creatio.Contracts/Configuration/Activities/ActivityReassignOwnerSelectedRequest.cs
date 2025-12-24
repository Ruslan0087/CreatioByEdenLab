using System.Collections.Generic;

namespace Expertus.Creatio.Contracts.Configuration.Activities;

public class ActivityReassignOwnerSelectedRequest
{
    public IEnumerable<Guid> SelectedIds { get; set; } = null!;
    public Guid NewOwnerId { get; set; }
    public DateTime? NewDate { get; set; }
}
