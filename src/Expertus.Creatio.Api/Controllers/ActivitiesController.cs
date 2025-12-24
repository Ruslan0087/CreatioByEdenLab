using Edenlab.Creatio.MessageBus;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.AspNet.Problems;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Contracts.Configuration.Activities;
using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.Activities.CheckActivityRecallDateTime;
using Expertus.Creatio.Core.Features.Activities.CheckActivityRecallThreshold;
using Expertus.Creatio.Core.Features.Activities.Commands;
using Expertus.Creatio.Core.Features.Activities.GetActivityRecallCount;
using Microsoft.AspNet.Mvc;
using System;
using System.Linq;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/activities")]
[ExposesProblemDetails]
public class ActivitiesController : ApiControllerBase
{
    private readonly IMediator _mediator;
    private readonly ICreatioBus _creatioBus;

    public ActivitiesController(
        IMediator mediator,
        ICreatioBus creatioBus)
    {
        _mediator = mediator;
        _creatioBus = creatioBus;
    }

    /// <summary>
    /// Creates new Lead from a given Activity.
    /// </summary>
    /// <param name="activityId">Activity for which Lead needs to be created.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created LeadId.</returns>
    [HttpPost("{activityId:guid}/leads")]
    [ProducesResponseType(StatusCodes.Status201Created, Description = "When new Lead is created")]
    public async Task<IActionResult> CreateLeadAsync(
        [FromRoute] Guid activityId, CancellationToken cancellationToken)
    {
        var leadId = await _mediator.Send(new CreateLeadFromIncomingCallActivityCommand(activityId), cancellationToken);
        return Created(leadId);
    }

    /// <summary>
    /// Changes Owner in Selected activities.
    /// </summary>
    /// <param name="request">Selected activities payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted.</returns>
    [HttpPost("owners/reassign/selected")]
    [ProducesResponseType(StatusCodes.Status202Accepted, Description = "Accepted for background processing")]
    public async Task<IActionResult> ReassignOwnerSelected(
        [FromBody] ActivityReassignOwnerSelectedRequest request,
        CancellationToken cancellationToken)
    {
        await _creatioBus.Publish(
            new ReassignActivityOwnerBySelectedMessage
            {
                SelectedIds = request.SelectedIds.ToArray(),
                NewOwnerId = request.NewOwnerId,
                NewDate = request.NewDate ?? default
            },
            cancellationToken);

        return Accepted();
    }

    /// <summary>
    /// Changes Owner in Filtered activities.
    /// </summary>
    /// <param name="request">Filter payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted.</returns>
    [HttpPost("owners/reassign/filter")]
    [ProducesResponseType(StatusCodes.Status202Accepted, Description = "Accepted for background processing")]
    public async Task<IActionResult> ReassignOwnerFilter(
        [FromBody] ActivityReassignOwnerFilterRequest request,
        CancellationToken cancellationToken)
    {
        await _creatioBus.Publish(
            new ReassignActivityOwnerByFilterMessage
            {
                Filter = request.Filter,
                NewOwnerId = request.NewOwnerId,
                NewDate = request.NewDate ?? default
            },
            cancellationToken);

        return Accepted();
    }

    /// <summary>
    /// Returns a count of available recalls for the Owner of activity.
    /// </summary>
    /// <param name="ownerId">Activity owner.</param>
    /// <param name="nextCallDate">Next call planned date.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Count of available recalls.</returns>
    [HttpGet("calls/recalls")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Successful response", Type = typeof(int))]
    public async Task<IActionResult> GetRecallCount(
        [FromQuery] Guid ownerId,
        [FromQuery] DateTime nextCallDate,
        CancellationToken cancellationToken)
    {
        var query = new GetActivityRecallCountQuery(ownerId, nextCallDate);
        var count = await _mediator.Send(query, cancellationToken);

        return Ok(count);
    }

    /// <summary>
    /// Validates, if activity call threshold is reached.
    /// </summary>
    /// <param name="activityId">Activity Id.</param>
    /// <param name="request">Call validation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{activityId:guid}/calls/recalls/threshold")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails), Description = "When re-call threshold validation fails")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails), Description = "When lead not found in activity with activityId")]
    public async Task<IActionResult> ValidateRecallThreshold(
        [FromRoute] Guid activityId,
        [FromBody] ActivityValidateRecallThresholdRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CheckActivityRecallThresholdCommand(activityId, request.CallResultTypeId, request.NoCall);
        await _mediator.Send(command, cancellationToken);

        return Ok();
    }

    /// <summary>
    /// Validates activity next call date and time.
    /// </summary>
    /// <param name="activityId">Activity Id.</param>
    /// <param name="request">Call validation payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{activityId:guid}/calls/recalls/date-time")]
    [ProducesResponseType(StatusCodes.Status200OK, Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails), Description = "When the date/time validation of the next activity call fails")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails), Description = "When activity not found by activityId")]
    public async Task<IActionResult> ValidateRecallDateTime(
        [FromRoute] Guid activityId,
        [FromBody] ActivityValidateRecallDateTimeRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CheckActivityRecallDateTimeCommand(activityId, request.NewDateTime);
        await _mediator.Send(command, cancellationToken);

        return Ok();
    }
}
