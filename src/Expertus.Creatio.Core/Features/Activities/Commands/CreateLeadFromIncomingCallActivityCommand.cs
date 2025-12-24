using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Activities.Commands;

public record CreateLeadFromIncomingCallActivityCommand(Guid ActivityId) : IRequest<Guid>;
