using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Abstractions.Clients.PdfService;
using Expertus.Creatio.Core.Features.PdfService.Commands;
using Expertus.Creatio.Core.Features.PdfService.Handlers;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.PdfService;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace Expertus.Creatio.Tests.Handlers;

public class SendReportInPdfServiceHandlerTests
{
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<IPdfServiceClient> _pdfServiceClientMock;
    private readonly SendReportInPdfServiceHandler _sut;
    private readonly Mock<IEntitySchemaManager> _entitySchemaManagerMock;
    private readonly CreatioFixture _fixture = new();

    public SendReportInPdfServiceHandlerTests()
    {
        _pdfServiceClientMock = new Mock<IPdfServiceClient>();
        _entitySchemaManagerMock = new Mock<IEntitySchemaManager>();
        _sut = new SendReportInPdfServiceHandler(
            _dbContext,
            _pdfServiceClientMock.Object,
            _entitySchemaManagerMock.Object,
            new NullLogger<SendReportInPdfServiceHandler>());
    }

    [Fact]
    public async Task Handle_ShouldCallSendReportAsync()
    {
        var sysModuleReportId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
           .With(x => x.Id, sysModuleReportId)
           .Create();
        _dbContext.Setup(sysModuleReport);
        var command = new SendReportInPdfServiceCommand(sysModuleReportId);

        await _sut.Handle(command, CancellationToken.None);

        _pdfServiceClientMock.Verify(x => x.SendReportAsync(It.IsAny<PdfServiceReport>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Call_With_Correct_PdfServiceReportColumns_Count()
    {
        var macrosSettings = "[{\"Caption\":\"Column1\",\"Path\":\"Path1\"},{\"Caption\":\"Column2\",\"Path\":\"Path2\"}]";
        var sysModuleReportId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.Id, sysModuleReportId)
            .With(x => x.MacrosSettings, macrosSettings)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var command = new SendReportInPdfServiceCommand(sysModuleReportId);

        await _sut.Handle(command, CancellationToken.None);

        _pdfServiceClientMock.Verify(
               x => x.SendReportAsync(It.Is<PdfServiceReport>(report =>
                   report.Columns != null! && report.Columns.Count() == 2)),
               Times.Once);
    }

    [Fact]
    public async Task Handle_Should_Call_With_Correct_PdfServiceReportColumns_Model()
    {
        const string macrosSettings = "[{\"Caption\":\"Column1\",\"Path\":\"Path1\"}]";
        var sysModuleReportId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.Id, sysModuleReportId)
            .With(x => x.MacrosSettings, macrosSettings)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var command = new SendReportInPdfServiceCommand(sysModuleReportId);

        await _sut.Handle(command, CancellationToken.None);

        _pdfServiceClientMock.Verify(
            x => x.SendReportAsync(It.Is<PdfServiceReport>(report =>
                report.Columns != null! &&
                report.Columns.FirstOrDefault()!.Name == "Column1" &&
                report.Columns.FirstOrDefault()!.Path == "Path1")),
            Times.Once);
    }


    [Fact]
    public async Task Handle_Should_Call_With_Correct_PdfServiceReportTable_Model()
    {
        const string macrosSettings = "[{\"Caption\":\"TableColumn1\",\"Path\":\"TablePath1\"}]";

        var sysModuleReportId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.Id, sysModuleReportId)
            .With(x => x.MacrosSettings, macrosSettings)
            .Create();
        _dbContext.Setup(sysModuleReport);

        var objectId = Guid.NewGuid();
        var sysModuleReportTable = _fixture.Build<SysModuleReportTable>()
            .With(x => x.SysModuleReportId, sysModuleReportId)
            .With(x => x.MacrosSettings, macrosSettings)
            .With(x => x.ObjectId, objectId)
            .Create();
        _dbContext.Setup(sysModuleReportTable);

        _entitySchemaManagerMock.Setup(x => x.GetSchemaById((Guid)sysModuleReportTable.ObjectId!).Name).Returns("SomeOtherTableName");

        var command = new SendReportInPdfServiceCommand(sysModuleReportId);

        await _sut.Handle(command, CancellationToken.None);

        _pdfServiceClientMock.Verify(
            x => x.SendReportAsync(It.Is<PdfServiceReport>(report =>
                report.Tables != null! &&
                report.Tables.First().Columns.First().Name == "TableColumn1" &&
                report.Tables.First().Columns.First().Path == "TablePath1" &&
                report.Tables.First().Entity == "SomeOtherTableName")),
            Times.Once);
    }
}
