using MediatR;
using System;
using System.Collections.Generic;

namespace Expertus.Creatio.Core.Features.Contracts.Commands;

public record MergeContractsFromOrderCommand(Guid OrderId) : IRequest<IEnumerable<IDictionary<string, object>>>;
