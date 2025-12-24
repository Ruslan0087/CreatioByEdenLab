using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Contracts.Commands;

public record CancelOrderContractsCommand(Guid OrderId) : IRequest;
