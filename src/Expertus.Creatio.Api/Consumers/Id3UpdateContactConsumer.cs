using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class Id3UpdateContactConsumer : IConsumer<Id3UpdateContact>
{
    private readonly IId3Service _id3Service;

    public Id3UpdateContactConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<Id3UpdateContact> context)
    {
        await _id3Service.UpdateContactAsync(context.Message.ContactId, context.CancellationToken);
    }
}
