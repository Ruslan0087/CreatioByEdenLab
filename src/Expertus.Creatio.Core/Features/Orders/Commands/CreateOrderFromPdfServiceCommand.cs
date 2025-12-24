using Expertus.Creatio.Data.PdfService;
using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Orders.Commands;

public record CreateOrderFromPdfServiceCommand(Guid ContactId, Guid CampaignParameterId) : IRequest<CreateOrderFromPdfServiceResult>;
