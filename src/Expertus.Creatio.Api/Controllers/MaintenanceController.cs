using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.AspNet.Mvc;

namespace Expertus.Creatio.Api.Controllers;

[Route("api/maintenance")]
[ExposesProblemDetails]
public class MaintenanceController : ApiControllerBase
{
    private readonly IMaintenanceService _maintenanceService;

    public MaintenanceController(
        IMaintenanceService maintenanceService)
    {
        _maintenanceService = maintenanceService;
    }

    /// <summary>
    /// Schedules the start of the system maintenance mode.
    /// </summary>
    /// <returns>Ok.</returns>
    [HttpPost("schedule")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Schedule()
    {
        _maintenanceService.ScheduleMaintenance();
        return Ok();
    }

    /// <summary>
    /// Cancels the system maintenance mode.
    /// </summary>
    /// <returns>Ok.</returns>
    [HttpPost("cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult Cancel()
    {
        _maintenanceService.CancelMaintenance();
        return Ok();
    }
}
