using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using MassTransit;

namespace Expertus.Creatio.Api.Consumers;

public class SysModuleReportConsumer : IConsumer<SysModuleReportMessage>
{
    private readonly IMediator _mediator;

    public SysModuleReportConsumer(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task Consume(ConsumeContext<SysModuleReportMessage> context)
    {
        await _mediator.Send(new SendReportInPdfServiceCommand(context.Message.Id));
    }
}
