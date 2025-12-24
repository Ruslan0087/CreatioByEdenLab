using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Activities.CheckActivityRecallThreshold;

public record CheckActivityRecallThresholdCommand(Guid ActivityId, Guid CallResultTypeId, bool NoCall) : IRequest;
