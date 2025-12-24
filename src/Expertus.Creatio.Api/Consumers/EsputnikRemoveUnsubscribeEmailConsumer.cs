using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class EsputnikRemoveUnsubscribeEmailConsumer : IConsumer<EsputnikRemoveUnsubscribeEmail>
{
    private readonly IEsputnikService _esputnikService;

    public EsputnikRemoveUnsubscribeEmailConsumer(IEsputnikService esputnikService)
    {
        _esputnikService = esputnikService;
    }

    public async Task Consume(ConsumeContext<EsputnikRemoveUnsubscribeEmail> context)
    {
        await _esputnikService.RemoveUnsubscribeEmailAsync(
            context.Message.ContactDirectionId,
            context.CancellationToken);
    }
}
