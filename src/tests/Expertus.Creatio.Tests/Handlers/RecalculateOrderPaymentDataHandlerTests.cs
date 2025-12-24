using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Core.Features.Orders.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Order = Expertus.Creatio.Data.Entities.Order;

namespace Expertus.Creatio.Tests.Handlers;

public class RecalculateOrderPaymentDataHandlerTests
{
    private readonly RecalculateOrderPaymentDataHandler _sut;
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly CreatioFixture _fixture = new();

    public RecalculateOrderPaymentDataHandlerTests()
    {
        _sut = new RecalculateOrderPaymentDataHandler(_dbContext);
    }

    [Fact]
    public async Task Handle_ShouldNot_ChangeOrder_When_NonSuitable_PaymentMethod()
    {
        var orderId = Guid.NewGuid();
        var inputOrder = _fixture
            .Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(inputOrder);
        var originOrder = inputOrder with { };

        await _sut.Handle(new RecalculateOrderPaymentDataCommand(orderId, Guid.NewGuid()), CancellationToken.None);

        var order = await _dbContext.Orders.FindAsync(orderId, CancellationToken.None);
        order.Should().BeEquivalentTo(originOrder);
    }

    [Fact]
    public async Task Handle_ShouldNot_ChangeOrder_WhenExists_ChildOperations()
    {
        var orderId = Guid.NewGuid();
        var oldTransactionId = Guid.NewGuid();
        var inputOrder = _fixture
            .Build<Order>()
            .With(x => x.Id, orderId)
            .With(x => x.BtcPaymentMethodId, DbConst.Payments.Methods.Advance)
            .Create();
        _dbContext.Setup(inputOrder);
        var originOrder = inputOrder with { };
        _dbContext.Setup(
            new BtcReceipt
            {
                Id = oldTransactionId,
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOperationTypeId = DbConst.Receipts.Types.Child,
                BtcOrderId = orderId,
                BtcMainReceiptId = oldTransactionId
            });

        await _sut.Handle(new RecalculateOrderPaymentDataCommand(orderId, oldTransactionId), CancellationToken.None);

        var order = await _dbContext.Orders.FindAsync(orderId, CancellationToken.None);
        order.Should().BeEquivalentTo(originOrder);
    }

    [Fact]
    public async Task Handle_ShouldNot_ChangeOrder_WhenExists_MainOperation()
    {
        var orderId = Guid.NewGuid();
        var oldTransactionId = Guid.NewGuid();
        var mainTransactionId = Guid.NewGuid();
        var inputOrder = _fixture
            .Build<Order>()
            .With(x => x.Id, orderId)
            .With(x => x.BtcPaymentMethodId, DbConst.Payments.Methods.Advance)
            .Create();
        _dbContext.Setup(inputOrder);
        var originOrder = inputOrder with { };
        _dbContext.Setup(
            new BtcReceipt
            {
                Id = oldTransactionId,
                BtcOperationTypeId = DbConst.Receipts.Types.Child,
                BtcMainReceiptId = mainTransactionId
            },
            new BtcReceipt
            {
                Id = mainTransactionId,
                BtcOperationTypeId = DbConst.Receipts.Types.Main,
                BtcOrderId = orderId
            });

        await _sut.Handle(new RecalculateOrderPaymentDataCommand(orderId, oldTransactionId), CancellationToken.None);

        var order = await _dbContext.Orders.FindAsync(orderId, CancellationToken.None);
        order.Should().BeEquivalentTo(originOrder);
    }

    [Fact]
    public async Task Handle_Should_ChangeOrder_WhenNotExists_AnyOperations_ForPrepayment()
    {
        var orderId = Guid.NewGuid();
        var oldTransactionId = Guid.NewGuid();
        var mainTransaction1Id = Guid.NewGuid();
        var mainTransaction2Id = Guid.NewGuid();
        var inputOrder = _fixture
            .Build<Order>()
            .With(x => x.Id, orderId)
            .With(x => x.BtcPaymentMethodId, DbConst.Payments.Methods.Advance)
            .With(x => x.Amount, 100m)
            .Create();
        _dbContext.Setup(inputOrder);
        var operations = new[]
        {
            new BtcReceipt
            {
                Id = oldTransactionId,
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = mainTransaction1Id,
                BtcOrderId = orderId,
                BtcOperationDate = new DateTime(2000, 1, 1),
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction1Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction1Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = mainTransaction2Id,
                BtcOrderId = orderId,
                BtcOperationDate = new DateTime(2002, 1, 1),
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction2Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction2Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            }
        };
        _dbContext.Setup(operations);

        await _sut.Handle(new RecalculateOrderPaymentDataCommand(orderId, oldTransactionId), CancellationToken.None);

        var order = (await _dbContext.Orders.FindAsync(orderId, CancellationToken.None))!;
        order.PaymentStatusId.Should().Be(DbConst.Payments.Statuses.Planned);
        order.BtcOrderStageId.Should().Be(DbConst.Orders.Stages.InProgress);
        order.PaymentAmount.Should().Be(
            operations.Where(x => x.Id != oldTransactionId && x.BtcOperationTypeId == DbConst.Receipts.Types.Child)
                .Sum(x => x.BtcAmount));
        order.BtcPaymentPercent.Should().Be(order.PaymentAmount / order.Amount);
        order.BtcPaymentDate.Should().Be(
            operations.Where(x => x.Id != oldTransactionId && x.BtcOperationTypeId == DbConst.Receipts.Types.Main)
                .Max(x => x.BtcOperationDate));
    }

    [Fact]
    public async Task Handle_Should_ChangeOrder_WhenNotExists_AnyOperations_ForGuaranteeLetter()
    {
        var orderId = Guid.NewGuid();
        var oldTransactionId = Guid.NewGuid();
        var mainTransaction1Id = Guid.NewGuid();
        var mainTransaction2Id = Guid.NewGuid();
        var inputOrder = _fixture
            .Build<Order>()
            .With(x => x.Id, orderId)
            .With(x => x.BtcPaymentMethodId, DbConst.Payments.Methods.Postpay)
            .With(x => x.BtcStatusGLId, DbConst.Orders.GlStatuses.ConfirmedGl)
            .With(x => x.Amount, 100m)
            .Create();
        _dbContext.Setup(inputOrder);
        var operations = new[]
        {
            new BtcReceipt
            {
                Id = oldTransactionId,
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = mainTransaction1Id,
                BtcOrderId = orderId,
                BtcOperationDate = new DateTime(2000, 1, 1),
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction1Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction1Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = mainTransaction2Id,
                BtcOrderId = orderId,
                BtcOperationDate = new DateTime(2002, 1, 1),
                BtcOperationTypeId = DbConst.Receipts.Types.Main
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction2Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            },
            new BtcReceipt
            {
                Id = Guid.NewGuid(),
                BtcOrderId = orderId,
                BtcMainReceiptId = mainTransaction2Id,
                BtcAmount = Random.Shared.Next(0, 1000),
                BtcOperationTypeId = DbConst.Receipts.Types.Child
            }
        };
        _dbContext.Setup(operations);

        await _sut.Handle(new RecalculateOrderPaymentDataCommand(orderId, oldTransactionId), CancellationToken.None);

        var order = (await _dbContext.Orders.FindAsync(orderId, CancellationToken.None))!;
        order.PaymentStatusId.Should().Be(DbConst.Payments.Statuses.Unpaid);
        order.PaymentAmount.Should().Be(
            operations.Where(x => x.Id != oldTransactionId && x.BtcOperationTypeId == DbConst.Receipts.Types.Child)
                .Sum(x => x.BtcAmount));
        order.BtcPaymentPercent.Should().Be(order.PaymentAmount / order.Amount);
        order.BtcPaymentDate.Should().Be(
            operations.Where(x => x.Id != oldTransactionId && x.BtcOperationTypeId == DbConst.Receipts.Types.Main)
                .Max(x => x.BtcOperationDate));
    }
}
