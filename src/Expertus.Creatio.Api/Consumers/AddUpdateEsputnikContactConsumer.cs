using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class AddUpdateEsputnikContactConsumer : IConsumer<AddUpdateEsputnikContact>
{
    private readonly IEsputnikService _esputnikService;

    public AddUpdateEsputnikContactConsumer(IEsputnikService esputnikService)
    {
        _esputnikService = esputnikService;
    }

    public async Task Consume(ConsumeContext<AddUpdateEsputnikContact> context)
    {
        await _esputnikService.AddUpdateContactAsync(context.Message.ContactId, null, context.CancellationToken);
    }
}
