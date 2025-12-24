using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Orders.Commands;

public record DetermineOrderPrintFormsCommand(Guid OrderId, IEnumerable<IDictionary<string, object>> Contracts)
    : IRequest<IEnumerable<IDictionary<string, object>>>;
