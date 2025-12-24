using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Orders.AddSelectedLotsToOrder;

public record AddSelectedLotsToOrderCommand(Guid OrderId, IEnumerable<Guid> Lots) : IRequest;
