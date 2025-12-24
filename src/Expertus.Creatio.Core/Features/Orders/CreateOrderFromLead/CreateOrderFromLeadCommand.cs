using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.CreateOrderFromLead;

public record CreateOrderFromLeadCommand(Guid LeadId) : IRequest<Guid>;
