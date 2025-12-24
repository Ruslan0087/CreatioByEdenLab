using AutoMapper;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.MessageBus;
using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using Expertus.Creatio.Contracts.Public.Esputnik;
using Expertus.Creatio.Data;
using Microsoft.AspNet.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Expertus.Creatio.Api.Controllers.Public;

[Route("api/public/esputnik")]
public class EsputnikController : ApiControllerBase
{
    private readonly ICreatioBus _creatioBus;
    private readonly IMapper _mapper;
    private readonly ILogger<EsputnikController> _logger;
    private readonly ISysSettingsService _sysSettingsService;

    public EsputnikController(
        ICreatioBus creatioBus,
        IMapper mapper,
        ILogger<EsputnikController> logger,
        ISysSettingsService sysSettingsService)
    {
        _creatioBus = creatioBus;
        _mapper = mapper;
        _logger = logger;
        _sysSettingsService = sysSettingsService;
    }

    /// <summary>
    /// Health check endpoint that Esputnik pulls to understand if Service is up.
    /// </summary>
    /// <returns>Ok.</returns>
    [HttpGet("webhooks")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public IActionResult HealthCheck()
    {
        return Ok();
    }

    /// <summary>
    /// Webhook handler to update status of email activity in Creatio.
    /// </summary>
    /// <param name="request">Webhook request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("webhooks")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> SaveContactEmailActivityAsync(
        IList<SaveEsputnikContactEmailActivityRequest>? request,
        CancellationToken cancellationToken)
    {
        if (request is null || request.Count == 0)
        {
            return Ok();
        }

        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.EsputnikWebhooksLogging))
        {
            _logger.LogInformation("Webhook save contact email activity request received {@Request}", request);
        }

        var validRequest = request.Where(x => x.ExternalRequestId != null && x.ExternalCustomerId != null);
        await _creatioBus.Publish(_mapper.Map<SaveEsputnikContactEmailActivity>(validRequest), cancellationToken);
        return Ok();
    }
}
