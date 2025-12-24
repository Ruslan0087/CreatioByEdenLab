using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.AddFilteredLotsToOrder;

public record AddFilteredLotsToOrderCommand(Guid OrderId, string Filter) : IRequest;
