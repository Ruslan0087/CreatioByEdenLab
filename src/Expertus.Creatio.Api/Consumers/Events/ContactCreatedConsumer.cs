using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Events.Contacts;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers.Events;

public class ContactCreatedConsumer : IConsumer<ContactCreated>
{
    private readonly IId3Service _id3Service;

    public ContactCreatedConsumer(IId3Service id3Service)
    {
        _id3Service = id3Service;
    }

    public async Task Consume(ConsumeContext<ContactCreated> context)
    {
        await _id3Service.PutContactAsync(context.Message.Id, context.CancellationToken);
    }
}
