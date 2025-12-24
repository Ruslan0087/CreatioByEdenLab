using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Receipts.Queries;
using Expertus.Creatio.Data;
using MediatR;
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Receipts.Handlers;

public class FindOrderByReceiptPurposeOfPaymentHandler : IRequestHandler<FindOrderByReceiptPurposeOfPaymentQuery, Guid>
{
    private readonly IDbContext _dbContext;

    public FindOrderByReceiptPurposeOfPaymentHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(
        FindOrderByReceiptPurposeOfPaymentQuery query,
        CancellationToken cancellationToken)
    {
        var purposeOfPayment = await FetchPurposeOfPaymentAsync(query.ReceiptId, cancellationToken);
        if (string.IsNullOrEmpty(purposeOfPayment))
        {
            return default;
        }

        var matches = RegularExpressions.Exactly10ConsecutiveDigits.Matches(purposeOfPayment);
        if (matches.Count == default)
        {
            matches = RegularExpressions.Exactly5ConsecutiveDigits.Matches(purposeOfPayment);
        }

        if (matches.Count == default)
        {
            return default;
        }

        foreach (Match match in matches)
        {
            var orderId = await FetchOrderIdAsync(match.Value, cancellationToken);
            if (orderId != default)
            {
                return orderId;
            }
        }

        return default;
    }

    private async Task<string?> FetchPurposeOfPaymentAsync(
        Guid receiptId,
        CancellationToken cancellationToken)
    {
        var purposeOfPayment = await _dbContext.Receipts
            .Where(x => x.Id == receiptId)
            .Select(x => x.BtcPurposeOfPayment)
            .FirstAsync(cancellationToken: cancellationToken);
        return purposeOfPayment;
    }

    private async Task<Guid> FetchOrderIdAsync(
        string number,
        CancellationToken cancellationToken)
    {
        var orderId = await _dbContext.Orders.AsNoTracking()
            .Where(x => x.Number == number)
            .Select(x => x.Id)
            .FirstOrDefaultAsync(cancellationToken: cancellationToken);
        return orderId;
    }
}
