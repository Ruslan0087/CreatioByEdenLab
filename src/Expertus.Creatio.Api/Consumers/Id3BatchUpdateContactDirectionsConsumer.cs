using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Id3;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class Id3BatchUpdateContactDirectionsConsumer : IConsumer<Id3BatchUpdateContactDirections>
{
    private readonly IId3Service _id3Service;

    public Id3BatchUpdateContactDirectionsConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<Id3BatchUpdateContactDirections> context)
    {
        await _id3Service.BatchUpdateContactDirectionsAsync(context.Message.DaysToProcess, context.CancellationToken);
    }
}
