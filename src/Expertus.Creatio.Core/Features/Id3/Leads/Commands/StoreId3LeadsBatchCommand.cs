using Edenlab.Creatio.EventSourcing;
using Expertus.Creatio.Core.Events.Leads;
using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Id3.Leads.Commands;

public record StoreId3LeadsBatchCommand(IEnumerable<Id3LeadReceived> Leads) : IRequest<Guid>, IEvents
{
    public IEnumerable<IEvent> Events => Leads;
}
