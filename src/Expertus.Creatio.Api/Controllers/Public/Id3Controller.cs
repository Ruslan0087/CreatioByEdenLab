using AutoMapper;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Web;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.AspNet.Filters;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Api.Filters;
using Expertus.Creatio.Contracts.Public.Id3.Leads;
using Expertus.Creatio.Contracts.Public.Id3.Lots;
using Expertus.Creatio.Contracts.Public.Id3.Orders;
using Expertus.Creatio.Core.Events.Leads;
using Expertus.Creatio.Core.Features.Id3.Leads.Commands;
using Expertus.Creatio.Core.Features.Id3.Lots.Queries;
using Expertus.Creatio.Core.Features.Id3.Orders.Commands;
using Expertus.Creatio.Core.Features.InvoiceInOrders.Commands;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.SysModuleReports.Queries;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Integrations.Id3;
using FluentValidation;
using Microsoft.AspNet.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Id3Response = Expertus.Creatio.Contracts.Public.Id3.Id3Response;

namespace Expertus.Creatio.Api.Controllers.Public;

[Route("api/public/id3")]
[Id3ErrorHandlerFilter]
[LoggingFilter]
public class Id3Controller : ApiControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IValidator<CreateId3OrderRequest> _createOrderValidator;
    private readonly IEventPublisher _eventPublisher;

    public Id3Controller(
        IMediator mediator,
        IMapper mapper,
        ISysSettingsService sysSettingsService,
        IValidator<CreateId3OrderRequest> createOrderValidator,
        IEventPublisher eventPublisher)
    {
        _mediator = mediator;
        _mapper = mapper;
        _sysSettingsService = sysSettingsService;
        _createOrderValidator = createOrderValidator;
        _eventPublisher = eventPublisher;
    }

    /// <summary>
    /// Stores leads batch from Id3 to process it asynchronously.
    /// </summary>
    /// <param name="request">Leads request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted response.</returns>
    [HttpPost("leads/batch")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Id3Response), Description = "When request is not valid or leads batch is empty")]
    public async Task<IActionResult> BatchCreateLeadsAsync(
        [FromBody] IEnumerable<Id3CreateLeadRequest>? request,
        CancellationToken cancellationToken)
    {
        if (request is null)
        {
            return Content(HttpStatusCode.BadRequest, new Id3Response
            {
                Error = "Request is not valid",
                ErrorCode = Id3Constants.ErrorCodes.Validation,
                Success = false
            });
        }

        var items = request.ToList();
        if (items.Count <= 0)
        {
            return Content(HttpStatusCode.BadRequest, new Id3Response
            {
                Error = "Lead batch is empty",
                ErrorCode = Id3Constants.ErrorCodes.BatchEmpty,
                Success = false
            });
        }

        var command = new StoreId3LeadsBatchCommand(
            _mapper.Map<IEnumerable<Id3LeadReceived>>(request));

        var batchId = await _mediator.Send(command, cancellationToken);

        return Content(HttpStatusCode.Accepted, new
        {
            batchId,
            items = items.Count
        });
    }

    /// <summary>
    /// Requeues leads batch. Only for error fixes.
    /// </summary>
    /// <param name="batchId">Batch Id to requeue.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Accepted response.</returns>
    [HttpGet("leads/batch/{batchId}/requeue")]
    [ProducesResponseType(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> RequeueBatchAsync([FromRoute] Guid batchId, CancellationToken cancellationToken)
    {
        await _eventPublisher.LeadId3BatchStored(batchId, cancellationToken);

        return Accepted();
    }

    /// <summary>
    /// Returns a list of active lots. Supports paging.
    /// </summary>
    /// <param name="page">Page number.</param>
    /// <param name="perPage">Per page count.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of active lots.</returns>
    [HttpGet("lots/active")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<Id3GetActiveLotsResponse>), Description = "Lots paged response")]
    public async Task<IActionResult> GetActiveLotsAsync(
        [FromQuery] int page = 1,
        [FromQuery] int perPage = 200,
        CancellationToken cancellationToken = default)
    {
        var response = await _mediator.Send(new GetActiveLotsQuery(page, perPage), cancellationToken);
        return Ok(_mapper.Map<Id3GetActiveLotsResponse>(response));
    }

    /// <summary>
    /// Creates Order from Id3 in Creatio.
    /// </summary>
    /// <param name="request">Order request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created OrderId.</returns>
    [HttpPost("orders")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CreateId3OrderResponse), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Id3Response), Description = "When request validation error occurs")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity, Type = typeof(Id3Response), Description = "When business logic error occurs in system")]
    public async Task<IActionResult> CreateOrderAsync(
        [FromBody] CreateId3OrderRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _createOrderValidator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, new Id3Response
                {
                    Success = false,
                    Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage,
                    ErrorCode = Id3Constants.ErrorCodes.Validation
                });
            }

            var command = _mapper.Map<CreateId3OrderCommand>(request);
            var orderId = await _mediator.Send(command, cancellationToken);
            var invoiceURL = default(string);
            if (_sysSettingsService.GetValue<bool>(SysSettingsConst.PdfServiceSyncEnabled))
            {
                var templateId = await _mediator.Send(new GetSysModuleReportByOrderQuery(orderId), cancellationToken);
                if (templateId != null)
                {
                    await _mediator.Send(new SendOrderDataToPdfServiceCommand(orderId, (Guid)templateId), cancellationToken);
                    invoiceURL = await _mediator.Send(new CreateInvoiceInOrderCommand(orderId, (Guid)templateId), cancellationToken);
                }
            }

            return Ok(new CreateId3OrderResponse
            {
                Success = true,
                OrderId = orderId,
                InvoiceURL = invoiceURL
            });
        }
        catch (BusinessException businessException)
        {
            return Content((HttpStatusCode)422, new Id3Response
            {
                Success = false,
                Error = businessException.Message,
                ErrorCode = businessException.ErrorCode
            });
        }
    }

    /// <summary>
    /// Returns active lots count.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Active lots count.</returns>
    [HttpGet("lots/active/count")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3GetActiveLotsCountResponse))]
    public async Task<IActionResult> GetActiveLotsCountAsync(CancellationToken cancellationToken)
    {
        var response = await _mediator.Send(new GetActiveLotsCountQuery(), cancellationToken);

        return Ok(new Id3GetActiveLotsCountResponse
        {
            Success = true,
            Count = response
        });
    }
}
