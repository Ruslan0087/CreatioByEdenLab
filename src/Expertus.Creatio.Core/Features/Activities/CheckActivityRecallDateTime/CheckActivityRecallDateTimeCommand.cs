using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Activities.CheckActivityRecallDateTime;

public record CheckActivityRecallDateTimeCommand(Guid ActivityId, DateTime NewDateTime) : IRequest;
