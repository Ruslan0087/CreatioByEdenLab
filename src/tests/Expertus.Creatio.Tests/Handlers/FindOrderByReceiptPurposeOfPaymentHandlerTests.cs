using Edenlab.Creatio.EntityFramework;
using Expertus.Creatio.Core.Features.Receipts.Handlers;
using Expertus.Creatio.Core.Features.Receipts.Queries;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Handlers;

public class FindOrderByReceiptPurposeOfPaymentHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly FindOrderByReceiptPurposeOfPaymentHandler _sut;

    public FindOrderByReceiptPurposeOfPaymentHandlerTests()
    {
        _sut = new FindOrderByReceiptPurposeOfPaymentHandler(_dbContext);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public async Task Handle_ShouldReturnDefaultGuid_WhenPurposeOfPayment_IsNullOrEmpty(string? purposeOfPayment)
    {
        var receiptId = Guid.NewGuid();
        _dbContext.Receipts.Add(new BtcReceipt
        {
            Id = receiptId,
            BtcPurposeOfPayment = purposeOfPayment
        });

        var orderId = await _sut.Handle(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), CancellationToken.None);

        orderId.Should().BeEmpty();
    }

    [Fact]
    public async Task Handle_ShouldReturnDefaultGuid_WhenPurposeOfPayment_NotMatchByRegex()
    {
        var receiptId = Guid.NewGuid();
        _dbContext.Receipts.Add(new BtcReceipt
        {
            Id = receiptId,
            BtcPurposeOfPayment = "test"
        });

        var orderId = await _sut.Handle(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), CancellationToken.None);

        orderId.Should().BeEmpty();
    }

    [Theory]
    [InlineData("#12345 of order")]
    [InlineData("#1234567890 of order")]
    public async Task Handle_ShouldReturnDefaultGuid_WhenNotFoundOrder_ByPurposeOfPayment(string? purposeOfPayment)
    {
        var receiptId = Guid.NewGuid();
        _dbContext.Receipts.Add(new BtcReceipt
        {
            Id = receiptId,
            BtcPurposeOfPayment = purposeOfPayment
        });

        var orderId = await _sut.Handle(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), CancellationToken.None);

        orderId.Should().BeEmpty();
    }

    [Theory]
    [InlineData("#12345 of order", "12345")]
    [InlineData("#1234567890 of order", "1234567890")]
    public async Task Handle_ShouldReturnOrderId_WhenFound_ByPurposeOfPayment(string? purposeOfPayment, string orderNumber)
    {
        var receiptId = Guid.NewGuid();
        _dbContext.Receipts.Add(new BtcReceipt
        {
            Id = receiptId,
            BtcPurposeOfPayment = purposeOfPayment
        });
        var expectedOrderId = Guid.NewGuid();
        _dbContext.Orders.Add(new Order
        {
            Id = expectedOrderId,
            Number = orderNumber
        });

        var orderId = await _sut.Handle(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), CancellationToken.None);

        orderId.Should().Be(expectedOrderId);
    }

    [Fact]
    public async Task Handle_ShouldReturnOrderId_FirstlyByExactly10ConsecutiveDigits()
    {
        var receiptId = Guid.NewGuid();
        _dbContext.Receipts.Add(new BtcReceipt
        {
            Id = receiptId,
            BtcPurposeOfPayment = "#54321#1234567890#"
        });
        var expectedOrderId = Guid.NewGuid();
        _dbContext.Orders.AddRange(new []
        {
            new Order
            {
                Id = expectedOrderId,
                Number = "1234567890"
            },
            new Order
            {
                Id = Guid.NewGuid(),
                Number = "54321"
            }
        });

        var orderId = await _sut.Handle(new FindOrderByReceiptPurposeOfPaymentQuery(receiptId), CancellationToken.None);

        orderId.Should().Be(expectedOrderId);
    }
}
