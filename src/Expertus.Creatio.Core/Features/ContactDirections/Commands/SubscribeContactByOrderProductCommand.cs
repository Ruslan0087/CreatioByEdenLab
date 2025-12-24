using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.ContactDirections.Commands;

public record SubscribeContactByOrderProductCommand(Guid ContactId, Guid ProductId) : IRequest;
