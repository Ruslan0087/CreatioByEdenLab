using Edenlab.Creatio.EventSourcing;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Core.Features.Id3.Leads.Commands;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Id3.Leads.Handlers;

public class StoreId3LeadsBatchHandler : IRequestHandler<StoreId3LeadsBatchCommand, Guid>
{
    private readonly IEventStore _eventStore;
    private readonly IEventPublisher _eventPublisher;

    public StoreId3LeadsBatchHandler(
        IEventStore eventStore,
        IEventPublisher eventPublisher)
    {
        _eventStore = eventStore;
        _eventPublisher = eventPublisher;
    }

    public async Task<Guid> Handle(StoreId3LeadsBatchCommand request, CancellationToken cancellationToken)
    {
        var batchId = Guid.NewGuid();

        await _eventStore.WriteAsync(batchId, request, "id3-leads", cancellationToken);
        await _eventPublisher.LeadId3BatchStored(batchId, cancellationToken);

        return batchId;
    }
}
