using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Core.Features.Orders.Commands;
using Expertus.Creatio.Core.Features.Orders.Handlers;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;
public class CreateOrderFromPdfServiceHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly CreateOrderFromPdfServiceHandler _sut;
    private readonly CreatioFixture _fixture = new();
    private readonly Mock<ISysSettingsService> _sysSettingsServiceMock;
    private readonly Mock<IDateTimeService> _dateTimeServiceMock;

    public CreateOrderFromPdfServiceHandlerTests()
    {
        _sysSettingsServiceMock = new Mock<ISysSettingsService>();
        _dateTimeServiceMock = new Mock<IDateTimeService>();
        _sut = new CreateOrderFromPdfServiceHandler(
            _dbContext,
            _sysSettingsServiceMock.Object,
            _dateTimeServiceMock.Object);
    }

    [Fact]
    public Task Handle_Should_Return_Exception_Call_With_Incorrect_MailingParamId()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        var exception = Assert.ThrowsAsync<BusinessException>(async () => await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None))?.Result;
        
        Assert.Equal($"Mailing params with Id {mailingParamId} not exists!", exception!.Message);
        return Task.CompletedTask;
    }

    [Fact]
    public Task HandleAsync_Shoud_Return_Exception_Call_With_Empry_LotId()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.Empty;
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        var exception = Assert.ThrowsAsync<BusinessException>(async () => await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None))?.Result;
        
        Assert.Equal($"Lot with {lotId} Id doesn't exist", exception!.Message);
        return Task.CompletedTask;
    }

    [Fact]
    public async Task HahdleAsync_Should_Create_One_Order()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";
        SetupLot(lotId);
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None);

        _dbContext.Orders.Count().Should().Be(1);
    }

    [Fact]
    public async Task HahdleAsync_Should_Create_One_Order_And_One_OrderProduct()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";
        SetupLot(lotId);
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);
        SetupBtcMainDial(lotId);

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None);

        _dbContext.Orders.Count().Should().Be(1);
        _dbContext.OrderProducts.Count().Should().Be(1);
    }

    [Fact]
    public async Task HandleAsync_Should_Create_One_InvoiceInOrders_With_Correct_Params()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";
        var pdfApiUrl = "https://pdfapi.com";
        SetupLot(lotId);
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);
        SetupBtcMainDial(lotId);
        SetupSysSettingsService();

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        var result = await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None);

        _dbContext.InvoiceInOrders.Count().Should().Be(1);
        var invoiceUrl = $"{pdfApiUrl}/api/v1/invoices/marketing/pdf?clientId={clientId}&requestId={mailingId}";
        _dbContext.InvoiceInOrders.Any(x => x.OrderId == result.OrderId && x.InvoiceURL ==invoiceUrl).Should().Be(true);
    }

    [Fact]
    public async Task HandleAsync_Shoud_Create_Order_With_Correct_Amount()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";

        SetupLot(lotId);
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);
        SetupBtcMainDial(lotId);
        SetupSysSettingsService();

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None);

        _dbContext.Orders.FirstOrDefault()!.Amount.Should().Be(100.0m);
        _dbContext.Orders.FirstOrDefault()!.BtcVATSum.Should().Be(20.0m);
        _dbContext.Orders.FirstOrDefault()!.BtcSummWithoutVAT.Should().Be(80.0m);
    }

    [Fact]
    public async Task HandleAsync_Shoud_Return_Correct_Result()
    {
        var clientId = Guid.NewGuid();
        var mailingParamId = Guid.NewGuid();
        var lotId = Guid.NewGuid();
        var sysModuleReportId = Guid.NewGuid();
        var mailingId = "SomeMailingId";
        SetupLot(lotId);
        SetupCampaignParameterInMailing(mailingParamId, lotId, sysModuleReportId, mailingId);
        SetupBtcMainDial(lotId);
        SetupSysSettingsService();

        var createOrderFromPdfServiceCommand = new CreateOrderFromPdfServiceCommand(clientId, mailingParamId);
        var result = await _sut.Handle(createOrderFromPdfServiceCommand, CancellationToken.None);
        result.Should().NotBeNull();
        result.Should().NotBeNull();
        result.OrderId.Should().Be(_dbContext.Orders.FirstOrDefault()!.Id);
        result.SysModuleReportId.Should().Be(sysModuleReportId);
    }


    private void SetupLot(Guid lotId)
    {
        var lot = _fixture.Build<BtcLot>()
            .With(x => x.Id, lotId)
            .Create();
        _dbContext.Setup(lot);
    }

    private void SetupCampaignParameterInMailing(Guid mailingParamId, Guid lotId, Guid sysModuleReportId, string mailingId)
    {
        var mailingParams = _fixture.Build<EdlCampaignParameterInMailing>()
            .With(x => x.Id, mailingParamId)
            .With(x => x.LotId, lotId)
            .With(x => x.SysModuleReportId, sysModuleReportId)
            .With(x => x.MailingId, mailingId)
            .Create();
        _dbContext.Setup(mailingParams);
    }

    private void SetupBtcMainDial(Guid lotId)
    {
        var btcMainDial = _fixture.Build<BtcMainDial>()
            .With(x => x.BtcLotVNaboreId, lotId)
            .With(x=> x.BtcNomenclatureId, new Guid())
            .With(x=>x.BtcPriceWithPDV, 100.0m)
            .With(x => x.BtcSumPDV, 20.0m)
            .With(x => x.BtcPriceWithPDV, 100.0m)
            .Create();
        _dbContext.Setup(btcMainDial);
    }

    private void SetupSysSettingsService()
    {
        var pdfApiUrl = "https://pdfapi.com";
        _sysSettingsServiceMock.Setup(x => x.GetValue<string>(SysSettingsConst.PdfApiUrl)).Returns(pdfApiUrl);
    }
}
