using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.InvoiceInOrders.Commands;
using Expertus.Creatio.Core.Features.InvoiceInOrders.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class CreateInvoiceInOrderHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly CreatioFixture _fixture = new();
    private readonly CreateInvoiceInOrderHandler _sut;
    private readonly Mock<ISysSettingsService> _sysSettingsServiceMock;

    public CreateInvoiceInOrderHandlerTests()
    {
        _sysSettingsServiceMock = new Mock<ISysSettingsService>();
        _sut = new CreateInvoiceInOrderHandler(_dbContext, _sysSettingsServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateInvoiceInOrder()
    {
        var orderId = Guid.NewGuid();
        var order = _fixture.Build<Order>()
            .With(x => x.Id, orderId)
            .Create();
        _dbContext.Setup(order);
        var templateId = Guid.NewGuid();
        var pdfApiUrl = "https://pdf-api.com";
        _sysSettingsServiceMock.Setup(x => x.GetValue<string>(SysSettingsConst.PdfApiUrl)).Returns(pdfApiUrl);

        var invoiceUrl = await _sut.Handle(new CreateInvoiceInOrderCommand(order.Id, templateId), CancellationToken.None);

        _dbContext.InvoiceInOrders.Any(x => x.OrderId == orderId && x.InvoiceURL == invoiceUrl).Should().Be(true);
    }
}
