using AutoMapper;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.MessageBus;
using Edenlab.Creatio.Web.AspNet;
using Edenlab.Creatio.Web.AspNet.Filters;
using Edenlab.Creatio.Web.AspNet.Problems;
using Edenlab.Creatio.Web.Attributes;
using Expertus.Creatio.Api.Filters;
using Expertus.Creatio.Contracts.Messages.Id3;
using Expertus.Creatio.Contracts.Public.Id3;
using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Features.Id3.Users.Commands;
using Expertus.Creatio.Core.Features.Id3.Users.CreateUser;
using Expertus.Creatio.Core.Features.Id3.Users.GetUserByEmail;
using Expertus.Creatio.Core.Features.Id3.Users.UpdateCareer;
using Expertus.Creatio.Core.Features.Id3.Users.UpdateDirections;
using Expertus.Creatio.Core.Features.Id3.Users.VerifyEmail;
using Expertus.Creatio.Data.Integrations.Id3;
using FluentValidation;
using Microsoft.AspNet.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using Id3Response = Expertus.Creatio.Contracts.Public.Id3.Id3Response;

namespace Expertus.Creatio.Api.Controllers.Public;

[Route("api/public/id3/users")]
[Id3ErrorHandlerFilter]
[LoggingFilter]
public class Id3UsersController : ApiControllerBase
{
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly ICreatioBus _creatioBus;
    private readonly ILogger<Id3UsersController> _logger;
    private readonly IValidator<UpdateId3UserRequest> _updateId3UserValidator;
    private readonly IValidator<UpdateId3EmailRequest> _updateEmailValidator;
    private readonly IValidator<UpdateId3UserCareersRequest> _updateUserCareersValidator;
    private readonly IValidator<UpdateId3UserDirectionRequest> _updateId3UserDirectionValidator;

    public Id3UsersController(
        IMediator mediator,
        IMapper mapper,
        ICreatioBus creatioBus,
        ILogger<Id3UsersController> logger,
        IValidator<UpdateId3UserRequest> updateId3UserValidator,
        IValidator<UpdateId3EmailRequest> updateEmailValidator,
        IValidator<UpdateId3UserCareersRequest> updateUserCareersValidator,
        IValidator<UpdateId3UserDirectionRequest> updateId3UserDirectionValidator)
    {
        _mediator = mediator;
        _mapper = mapper;
        _creatioBus = creatioBus;
        _logger = logger;
        _updateId3UserValidator = updateId3UserValidator;
        _updateEmailValidator = updateEmailValidator;
        _updateUserCareersValidator = updateUserCareersValidator;
        _updateId3UserDirectionValidator = updateId3UserDirectionValidator;
    }

    /// <summary>
    /// Gets a user info by specified email in query.
    /// </summary>
    /// <param name="email">User email.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>User info.</returns>
    [HttpGet]
    [ExposesProblemDetails]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3UserResponse), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ProblemDetails), Description = "When request validation error occurs")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails), Description = "When user not found by email")]
    public async Task<IActionResult> GetUserAsync(
        [FromQuery] string email,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(email))
        {
            return Problem(
                detail: "Email is required",
                statusCode: StatusCodes.Status400BadRequest,
                extensions: new Id3ProblemExtensions(Id3Constants.ErrorCodes.EmailRequired));
        }

        try
        {
            var user = await _mediator.Send(new GetId3UserByEmailQuery(email), cancellationToken);
            return Ok(_mapper.Map<Id3UserResponse>(user));
        }
        catch (EntityNotFoundException notFound)
        {
            _logger.LogError(notFound, "Id3 user not found by email {Email}", email);
            return Problem(
                detail: "User not found",
                statusCode: StatusCodes.Status404NotFound,
                extensions: new Id3ProblemExtensions(Id3Constants.ErrorCodes.UserNotFound)
                {
                    ["email"] = email
                });
        }
    }

    /// <summary>
    /// Creates a new User in Creatio.
    /// </summary>
    /// <param name="request">User request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created user.</returns>
    [HttpPost]
    [ExposesProblemDetails]
    [Validate]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(Id3UserResponse), Description = "When user is created successfully")]
    public async Task<IActionResult> CreateUserAsync(
        [FromBody] CreateId3UserRequest request,
        CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateId3UserCommand>(request);
        var result = await _mediator.Send(command, cancellationToken);
        var response = _mapper.Map<Id3UserResponse>(result);

        return Created($"/0/api/public/id3/users?email={response.Email}", response);
    }

    /// <summary>
    /// Updates a User in Creatio, found by userId.
    /// </summary>
    /// <param name="userId">UserId from Id3.</param>
    /// <param name="request">User request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{userId}/update")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3Response), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(Id3Response), Description = "When user not found by userId")]
    public async Task<IActionResult> UpdateUserAsync(
        [FromRoute] string userId,
        [FromBody] UpdateId3UserRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _updateId3UserValidator.ValidateAsync(request, cancellationToken);

            if (!validationResult.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, new Id3Response
                {
                    Success = false,
                    Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage,
                    ErrorCode = Id3Constants.ErrorCodes.Validation
                });
            }

            var command = new UpdateId3UserCommand(userId);
            _mapper.Map(request, command);
            await _mediator.Send(command, cancellationToken);

            return Id3Ok();
        }
        catch (EntityNotFoundException)
        {
            return Content(HttpStatusCode.NotFound, new Id3Response
            {
                Success = false,
                Error = "User not found",
                ErrorCode = Id3Constants.ErrorCodes.UserNotFound
            });
        }
    }

    /// <summary>
    /// Updates an email of a User in Creatio.
    /// </summary>
    /// <param name="userId">UserId from Id3.</param>
    /// <param name="request">Emails request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{userId}/emails")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3Response), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(Id3Response), Description = "When request validation error occurs")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(Id3Response), Description = "When user not found by userId")]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity, Type = typeof(Id3Response), Description = "When business logic error occurs in a system")]
    public async Task<IActionResult> UpdateEmailAsync(
        [FromRoute] string userId,
        [FromBody] UpdateId3EmailRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _updateEmailValidator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, new Id3Response
                {
                    Success = false,
                    Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage,
                    ErrorCode = validationResult.Errors.FirstOrDefault()?.ErrorCode
                });
            }

            var command = new UpdateId3EmailCommand(userId);
            _mapper.Map(request, command);
            await _mediator.Send(command, cancellationToken);

            return Id3Ok();
        }
        catch (EntityNotFoundException)
        {
            return Content(HttpStatusCode.NotFound, new Id3Response
            {
                Success = false,
                Error = $"User not found with {userId} userId",
                ErrorCode = Id3Constants.ErrorCodes.UserNotFound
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
    /// Updates careers for a User in Creatio.
    /// </summary>
    /// <param name="userId">UserId from Id3.</param>
    /// <param name="request">Careers to update for a User.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{userId}/careers")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3Response), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(Id3Response), Description = "When user not found by userId")]
    public async Task<IActionResult> UpdateUserCareersAsync(
        [FromRoute] string userId,
        [FromBody] UpdateId3UserCareersRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var validationResult = await _updateUserCareersValidator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                return Content(HttpStatusCode.BadRequest, new Id3Response
                {
                    Success = false,
                    Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage,
                    ErrorCode = validationResult.Errors.FirstOrDefault()?.ErrorCode
                });
            }

            var command = new UpdateId3UserCareersCommand(userId);
            _mapper.Map(request, command);
            await _mediator.Send(command, cancellationToken);

            return Id3Ok();
        }
        catch (EntityNotFoundException)
        {
            return Content(HttpStatusCode.NotFound, new Id3Response
            {
                Success = false,
                Error = $"User not found with {userId} userId",
                ErrorCode = Id3Constants.ErrorCodes.UserNotFound
            });
        }
    }

    /// <summary>
    /// Updates user subscriptions.
    /// </summary>
    /// <param name="userId">UserId from Id3.</param>
    /// <param name="request">Subscriptions request payload.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{userId}/subscriptions")]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Id3Response), Description = "Successful response")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(Id3Response), Description = "When user not found by userId")]
    public async Task<IActionResult> UpdateDirectionsAsync(
        [FromRoute] string userId,
        [FromBody] ICollection<UpdateId3UserDirectionRequest> request,
        CancellationToken cancellationToken)
    {
        try
        {
            foreach (var userDirection in request)
            {
                var validationResult = await _updateId3UserDirectionValidator.ValidateAsync(userDirection, cancellationToken);
                if (!validationResult.IsValid)
                {
                    return Content(HttpStatusCode.NotFound, new Id3Response
                    {
                        Success = false,
                        Error = validationResult.Errors.FirstOrDefault()?.ErrorMessage,
                        ErrorCode = validationResult.Errors.FirstOrDefault()?.ErrorCode
                    });
                }
            }

            var userDirections = _mapper.Map<ICollection<UpdateId3UserDirectionRequest>, ICollection<UserDirection>>(request);
            var command = new UpdateId3UserDirectionsCommand(userId, userDirections);
            await _mediator.Send(command, cancellationToken);

            return Id3Ok();
        }
        catch (EntityNotFoundException)
        {
            return Content(HttpStatusCode.NotFound, new Id3Response
            {
                Success = false,
                Error = $"User not found with {userId} userId",
                ErrorCode = Id3Constants.ErrorCodes.UserNotFound
            });
        }
    }

    /// <summary>
    /// Verifies email for specified user.
    /// </summary>
    /// <param name="userId">UserId from Id3.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpPost("{userId}/email/verify")]
    [ExposesProblemDetails]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ProblemDetails), Description = "When system is unable to verify user email")]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ProblemDetails), Description = "When user not found by userId")]
    public async Task<IActionResult> VerifyEmailAsync([FromRoute] string userId, CancellationToken cancellationToken)
    {
        try
        {
            await _mediator.Send(new Id3VerifyUserEmailCommand(userId), cancellationToken);
            return Ok();
        }
        catch (EntityNotFoundException notFound)
        {
            _logger.LogError(notFound, "Id3 user not found by {UserId}", userId);
            return Problem(
                detail: "User not found",
                statusCode: StatusCodes.Status404NotFound,
                extensions: new Id3ProblemExtensions(Id3Constants.ErrorCodes.UserNotFound) { ["userId"] = userId });
        }
        catch (BusinessException businessException)
        {
            _logger.LogError(businessException, "Errors occured while verifying user email from Id3");
            return Problem(
                detail: businessException.Message,
                statusCode: StatusCodes.Status409Conflict,
                extensions: new Id3ProblemExtensions(Id3Constants.ErrorCodes.EmailEmpty) { ["userId"] = userId });
        }
    }

    /// <summary>
    /// Updates user directions.
    /// </summary>
    /// <param name="forDays">For last N days.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Ok.</returns>
    [HttpGet("subscriptions/batch")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> BatchUpdateContactDirectionsAsync(
        [FromQuery] int forDays = 1,
        CancellationToken cancellationToken = default)
    {
        await _creatioBus.Publish(new Id3BatchUpdateContactDirections { DaysToProcess = forDays }, cancellationToken);

        return Ok();
    }

    private IActionResult Id3Ok()
    {
        return Ok(new Id3Response
        {
            Success = true
        });
    }
}
