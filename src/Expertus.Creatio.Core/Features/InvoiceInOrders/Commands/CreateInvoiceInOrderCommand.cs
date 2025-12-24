using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.InvoiceInOrders.Commands;

public record CreateInvoiceInOrderCommand(Guid OrderId, Guid TemplateId) : IRequest<string>;
