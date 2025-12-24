using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Events.Leads;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events.Leads;

public class LeadId3BatchStoredConsumer : IConsumer<LeadId3BatchStored>
{
    private readonly IId3Service _id3Service;

    public LeadId3BatchStoredConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<LeadId3BatchStored> context)
    {
        await _id3Service.CreateLeadsAsync(context.Message.BatchId, context.CancellationToken);
    }
}
