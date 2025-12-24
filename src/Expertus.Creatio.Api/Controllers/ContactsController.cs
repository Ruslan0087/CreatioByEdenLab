using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Contracts.Configuration;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using Microsoft.AspNet.Mvc;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/v1/contacts")]
[ExposesProblemDetails]
public class ContactsController : ApiControllerBase
{
    private readonly IMediator _mediator;

    public ContactsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Changes contacts jobs to a new value.
    /// </summary>
    /// <param name="request">Job request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("job")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateContactsJob(
        [FromBody] UpdateContactsJobRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new UpdateContactsJobCommand(request.CurrentJobId, request.NewJobId),
            cancellationToken);
        return Ok();
    }
}
