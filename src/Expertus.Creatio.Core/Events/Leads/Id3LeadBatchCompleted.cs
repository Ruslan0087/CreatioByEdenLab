using Edenlab.Creatio.EventSourcing;
using System;

namespace Expertus.Creatio.Core.Events.Leads;

public class Id3LeadBatchCompleted : IEvent
{
    public Guid EventId { get; } = Guid.NewGuid();
}
