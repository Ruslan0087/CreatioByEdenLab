using AutoMapper;
using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Contracts.Configuration.Orders;
using Expertus.Creatio.Core.Features.OrderProducts.Queries;
using Expertus.Creatio.Core.Features.Orders.AddFilteredLotsToOrder;
using Expertus.Creatio.Core.Features.Orders.AddSelectedLotsToOrder;
using Microsoft.AspNet.Mvc;
using System;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/orders")]
[ExposesProblemDetails]
public class OrderController : ApiControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;

    public OrderController(
        IMediator mediator,
        IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpGet("products/end-date")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(string))]
    public async Task<IActionResult> CalculateOrderProductEndDateAsync(
        [System.Web.Http.FromUri(Name = "")] CalculateOrderProductEndDateRequest request,
        CancellationToken cancellationToken)
    {
        var query = _mapper.Map<CalculateOrderProductEndDateQuery>(request);
        var result = await _mediator.Send(query, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Adds selected lots products to Order.
    /// </summary>
    /// <param name="orderId">Order for adding lots.</param>
    /// <param name="request">Selected Lots request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{orderId:guid}/lots/selected")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Successful response")]
    public async Task<IActionResult> AddSelectedLotProductsToOrder(
        [FromRoute] Guid orderId,
        [FromBody] AddSelectedLotsToOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddSelectedLotsToOrderCommand(orderId, request.Lots);
        await _mediator.Send(command, cancellationToken);

        return Ok();
    }

    /// <summary>
    /// Adds filtered lots products to Order.
    /// </summary>
    /// <param name="orderId">Order for adding lots.</param>
    /// <param name="request">Filtered Lots request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{orderId:guid}/lots/filtered")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Successful response")]
    public async Task<IActionResult> AddFilteredLotProductsToOrder(
        [FromRoute] Guid orderId,
        [FromBody] AddFilteredLotsToOrderRequest request,
        CancellationToken cancellationToken)
    {
        var command = new AddFilteredLotsToOrderCommand(orderId, request.Filter);
        await _mediator.Send(command, cancellationToken);

        return Ok();
    }
}
