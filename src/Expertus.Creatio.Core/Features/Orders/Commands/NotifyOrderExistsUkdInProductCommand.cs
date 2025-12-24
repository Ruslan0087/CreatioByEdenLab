using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.Commands;

public record NotifyOrderExistsUkdInProductCommand(Guid OrderId, Guid ContactId) : IRequest;
