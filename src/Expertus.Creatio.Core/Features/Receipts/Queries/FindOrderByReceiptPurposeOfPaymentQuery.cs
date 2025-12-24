using MediatR;
using System;

namespace Expertus.Creatio.Core.Features.Receipts.Queries;

public record FindOrderByReceiptPurposeOfPaymentQuery(Guid ReceiptId) : IRequest<Guid>;
