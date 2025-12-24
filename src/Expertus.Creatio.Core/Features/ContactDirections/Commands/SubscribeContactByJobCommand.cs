using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.ContactDirections.Commands;

public record SubscribeContactByJobCommand(Guid ContactId, Guid JobId) : IRequest;
