using Edenlab.Creatio.EventSourcing;
using Expertus.Creatio.Core.Events.Leads;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Projection;

public class Id3LeadBatch : IProjection
{
    public int Version { get; set; }
    public ICollection<Id3LeadReceived> Leads { get; } = new List<Id3LeadReceived>();
    public Guid BatchId { get; set; }
    public bool IsCompleted { get; private set; }

    public void ApplyEvent(IEvent @event)
    {
        if (@event is Id3LeadReceived leadCreated)
        {
            Leads.Add(leadCreated);
        }

        if (@event is Id3LeadBatchCompleted)
        {
            IsCompleted = true;
        }
    }
}
