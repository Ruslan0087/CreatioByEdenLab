using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.Commands;

public record RecalculateOrderPaymentDataCommand(Guid OrderId, Guid OldTransactionId) : IRequest;
