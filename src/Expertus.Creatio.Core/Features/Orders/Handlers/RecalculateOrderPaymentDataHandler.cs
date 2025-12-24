using Edenlab.Creatio;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Orders.Handlers;

public class RecalculateOrderPaymentDataHandler : IRequestHandler<RecalculateOrderPaymentDataCommand>
{
    private readonly IDbContext _dbContext;

    public RecalculateOrderPaymentDataHandler(
        IDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Unit> Handle(
        RecalculateOrderPaymentDataCommand command,
        CancellationToken cancellationToken)
    {
        var order = await _dbContext.Orders.FindAsync(command.OrderId, cancellationToken);
        order = Throw.IfEntityNull(order, command.OrderId);

        if (order.BtcPaymentMethodId != DbConst.Payments.Methods.Advance &&
            (order.BtcPaymentMethodId != DbConst.Payments.Methods.Postpay ||
                order.BtcStatusGLId != DbConst.Orders.GlStatuses.ConfirmedGl))
        {
            return Unit.Value;
        }

        var receipts = await FetchReceiptsAsync(command.OrderId, command.OldTransactionId, cancellationToken);
        var oldTransaction = receipts.First(x => x.Id == command.OldTransactionId);
        if (ExistsTransactions(receipts, oldTransaction))
        {
            return Unit.Value;
        }

        UpdateOrder(order, receipts.Where(x => x != oldTransaction).ToList());
        await _dbContext.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }

    private static void UpdateOrder(Order order, ICollection<BtcReceipt> receipts)
    {
        if (order.BtcPaymentMethodId == DbConst.Payments.Methods.Advance)
        {
            order.BtcOrderStageId = DbConst.Orders.Stages.InProgress;
        }

        order.PaymentAmount = receipts.Where(x => x.BtcOperationTypeId == DbConst.Receipts.Types.Child)
            .Sum(x => x.BtcAmount);
        order.BtcPaymentPercent = order.Amount == default
            ? default
            : order.PaymentAmount / order.Amount;
        order.BtcPaymentDate = receipts.Where(x => x.BtcOperationTypeId == DbConst.Receipts.Types.Main)
            .Max(x => x.BtcOperationDate);

        SetOrderPaymentStatus(order);
    }

    private async Task<IList<BtcReceipt>> FetchReceiptsAsync(
        Guid orderId,
        Guid oldTransactionId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.Receipts
            .Where(x => x.BtcOrderId == orderId || x.Id == oldTransactionId)
            .Select(x => new BtcReceipt
            {
                Id = x.Id,
                BtcOperationTypeId = x.BtcOperationTypeId,
                BtcMainReceiptId = x.BtcMainReceiptId,
                BtcAmount = x.BtcAmount,
                BtcOperationDate = x.BtcOperationDate
            })
            .ToListAsync(cancellationToken);
    }

    private static bool ExistsTransactions(
        IEnumerable<BtcReceipt> receipts,
        BtcReceipt oldTransaction)
    {
        return oldTransaction.BtcOperationTypeId == DbConst.Receipts.Types.Main
            ? receipts.Any(x =>
                x.BtcOperationTypeId == DbConst.Receipts.Types.Child && x.BtcMainReceiptId == oldTransaction.Id)
            : receipts.Any(x =>
                x.Id == oldTransaction.BtcMainReceiptId && x.BtcOperationTypeId == DbConst.Receipts.Types.Main);
    }

    private static void SetOrderPaymentStatus(Order order)
    {
        order.PaymentStatusId = order.BtcPaymentPercent switch
        {
            0 => DbConst.Payments.Statuses.Unpaid,
            < 0.97m => DbConst.Payments.Statuses.PartiallyPaid,
            >= 0.97m and <= 1 => DbConst.Payments.Statuses.Paid,
            > 1 => DbConst.Payments.Statuses.Overpayment
        };
    }
}
