using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Core.Features.Orders.CreateOrderFromLead;
using Microsoft.AspNet.Mvc;
using System;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/leads")]
[ExposesProblemDetails]
public class LeadsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public LeadsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Creates a new Order for given Lead.
    /// </summary>
    /// <param name="leadId">LeadId from Creatio.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created OrderId.</returns>
    [HttpPost("{leadId:guid}/orders")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateOrderFromLeadAsync([FromRoute] Guid leadId, CancellationToken cancellationToken)
    {
        var orderId = await _mediator.Send(new CreateOrderFromLeadCommand(leadId), cancellationToken);
        return Created(orderId);
    }
}
