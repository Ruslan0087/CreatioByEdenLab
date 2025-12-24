using AutoMapper;
using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Expertus.Creatio.Contracts.Public.PdfService;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Microsoft.AspNet.Mvc;

namespace Expertus.Creatio.Api.Controllers.Public;

[Route("api/public/orders")]
public class OrderPublicController : ApiControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public OrderPublicController(
        IMediator mediator,
        IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    /// <summary>
    /// Creates order from Pdf Service.
    /// </summary>
    /// <param name="request">Order request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created OrderId.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Description = "When order is created")]
    public async Task<IActionResult> CreateOrderFromPdfServiceAsync(
        [FromBody] CreateOrderFromPdfServiceRequest request,
        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateOrderFromPdfServiceCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);
        await _mediator.Send(new SendOrderDataToPdfServiceCommand(result.OrderId, result.SysModuleReportId), cancellationToken);
        return Created(result.OrderId);
    }
}
