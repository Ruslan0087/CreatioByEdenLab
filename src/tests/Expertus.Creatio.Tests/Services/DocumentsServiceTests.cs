using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Core.Services;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Moq;

namespace Expertus.Creatio.Tests.Services;

public class DocumentsServiceTests
{
    private readonly CreatioFixture _fixture = new();
    private readonly ExpertusTestDbContext _dbContext = new();
    private readonly Mock<IEntitySchemaManager> _mockEntitySchemaManager = new();
    private readonly Mock<ISysSettingsService> _mockSysSettingsService = new();
    private readonly Mock<IDateTimeService> _mockDateTimeService = new();
    private readonly Mock<IPrintFormSettingsRepository> _mockPrintFormSettingsRepository = new();
    private readonly DocumentsService _sut;

    public DocumentsServiceTests()
    {
        _sut = new DocumentsService(
            _dbContext,
            _mockEntitySchemaManager.Object,
            _mockSysSettingsService.Object,
            _mockDateTimeService.Object,
            _mockPrintFormSettingsRepository.Object);
    }

    [Fact]
    public async Task PreparePrintFormDocumentAsync_ThrowsBusinessException_WhenSysEntitySchemaId_IsNull()
    {
        // arrange
        var printFormId = Guid.NewGuid();
        _dbContext.Setup(new SysModuleReport { Id = printFormId });

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(printFormId, Guid.Empty, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<BusinessException>()
            .WithMessage($"SysEntitySchemaId is not provided in SysModuleReport with {printFormId}");
    }

    [Fact]
    public async Task PreparePrintFormDocumentAsync_ThrowsNotImplementedException_ForUnsupportedSchema()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("UnsupportedSchema");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, Guid.Empty, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<NotImplementedException>();
    }

    [Fact]
    public async Task PrepareContractDocumentAsync_ThrowsEntityNotFoundException_WhenContract_NotFound()
    {
        // arrange
        var contractId = Guid.NewGuid();
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contractId, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage($"Entity Contract not found by Id {contractId}");
    }

    [Fact]
    public async Task PrepareOrderDocumentAsync_ThrowsEntityNotFoundException_WhenOrder_NotFound()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Order");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, orderId, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<EntityNotFoundException>()
            .WithMessage($"Entity Order not found by Id {orderId}");
    }

    [Fact]
    public async Task PrepareContractDocumentAsync_ThrowsBusinessException_WhenDocumentTypeId_NotFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var contract = _fixture.Build<Contract>().Create();
        _dbContext.Setup(contract);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contract.Id, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<BusinessException>()
            .WithMessage($"Document type is not provided for printing form with {sysModuleReport.Id}");
    }

    [Fact]
    public async Task PrepareOrderDocumentAsync_ThrowsBusinessException_WhenDocumentTypeId_NotFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var order = _fixture.Build<Order>().Create();
        _dbContext.Setup(order);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Order");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, order.Id, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<BusinessException>()
            .WithMessage($"Document type is not provided for printing form with {sysModuleReport.Id}");
    }

    [Fact]
    public async Task CreateOrUpdateContractDocumentAsync_ShouldUpdate_Document_WithEdlIsSettingsModified_IfDocumentFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var contract = _fixture.Build<Contract>().Create();
        _dbContext.Setup(contract);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        var document = _fixture.Build<Document>()
            .With(x => x.ContractId, contract.Id)
            .With(x => x.OrderId, contract.BtcOrderId)
            .With(x => x.TypeId, printFormDocumentType.DocumentTypeId)
            .With(x => x.EdlTemplateId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(document);
        _mockPrintFormSettingsRepository.Setup(x =>
            x.IsOrderValuesChangedAsync(contract.BtcOrderId!.Value, sysModuleReport.Id, false)).ReturnsAsync(true);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.SiteUrl)).Returns("https://example.com");

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contract.Id, Guid.Empty);

        // assert
        var resultDocuments = await _dbContext.Documents.ToListAsync();
        resultDocuments.Should().HaveCount(1);
        resultDocuments[0].Should().Be(document);
        resultDocuments[0].EdlIsSettingsModified.Should().BeTrue();
        resultDocuments[0].Files.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task CreateOrUpdateOrderDocumentAsync_ShouldUpdate_Document_WithEdlIsSettingsModified_IfDocumentFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var order = _fixture.Build<Order>().Create();
        _dbContext.Setup(order);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        var document = _fixture.Build<Document>()
            .With(x => x.OrderId, order.Id)
            .With(x => x.TypeId, printFormDocumentType.DocumentTypeId)
            .With(x => x.EdlTemplateId, sysModuleReport.Id)
            .Without(x => x.ContractId)
            .Create();
        _dbContext.Setup(document);
        _mockPrintFormSettingsRepository.Setup(x =>
            x.IsOrderValuesChangedAsync(order.Id, sysModuleReport.Id, false)).ReturnsAsync(true);
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Order");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.SiteUrl)).Returns("https://example.com");

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, order.Id, Guid.Empty);

        // assert
        var resultDocuments = await _dbContext.Documents.ToListAsync();
        resultDocuments.Should().HaveCount(1);
        resultDocuments[0].Should().Be(document);
        resultDocuments[0].EdlIsSettingsModified.Should().BeTrue();
        resultDocuments[0].Files.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task CreateOrUpdateContractDocumentAsync_ShouldCreate_Document_IfDocument_NotFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var contract = _fixture.Build<Contract>().Create();
        _dbContext.Setup(contract);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        _dbContext.Setup(_fixture.Build<PrintFormSetting>().With(x => x.SysModuleReportId, sysModuleReport.Id).Create());
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.SiteUrl)).Returns("https://example.com");

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contract.Id, Guid.Empty);

        // assert
        var documents = await _dbContext.Documents.ToListAsync();
        documents.Should().HaveCount(1);
        documents.First().Files.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task CreateOrUpdateOrderDocumentAsync_ShouldCreate_Document_IfDocument_NotFound()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var order = _fixture.Build<Order>().Create();
        _dbContext.Setup(order);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        _dbContext.Setup(_fixture.Build<PrintFormSetting>().With(x => x.SysModuleReportId, sysModuleReport.Id).Create());
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Order");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.SiteUrl)).Returns("https://example.com");

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, order.Id, Guid.Empty);

        // assert
        var documents = await _dbContext.Documents.ToListAsync();
        documents.Should().HaveCount(1);
        documents.First().Files.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public async Task ConstructDocumentUrl_ThrowsBusinessException_IfSysSettingValue_IsEmpty()
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .Create();
        _dbContext.Setup(sysModuleReport);
        var order = _fixture.Build<Order>().Create();
        _dbContext.Setup(order);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        var document = _fixture.Build<Document>()
            .With(x => x.OrderId, order.Id)
            .With(x => x.TypeId, printFormDocumentType.DocumentTypeId)
            .With(x => x.EdlTemplateId, sysModuleReport.Id)
            .Without(x => x.ContractId)
            .Create();
        _dbContext.Setup(document);
        _dbContext.Setup(_fixture.Build<PrintFormSetting>().With(x => x.SysModuleReportId, sysModuleReport.Id).Create());
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Order");

        // act
        var action = async () => await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, order.Id, Guid.Empty);

        // assert
        await action.Should().ThrowAsync<BusinessException>()
            .WithMessage($"SysSetting {SysSettingsConst.SiteUrl} value is empty.");
    }

    [Theory]
    [InlineData("781b710f-99a6-40df-b202-d55fa624b285", "38ab9812-9bba-4eb8-86d0-8f352cd0229c",
        "https://pdf-service-dev.superduper.company.io",
        "https://pdf-service-dev.superduper.company.io/api/v1/print-forms/781b710f-99a6-40df-b202-d55fa624b285?recordId=38ab9812-9bba-4eb8-86d0-8f352cd0229c")]
    [InlineData("781b710f-99a6-40df-b202-d55fa624b285", "38ab9812-9bba-4eb8-86d0-8f352cd0229c",
        "https://pdf-service.superduper.company.io/dev/",
        "https://pdf-service.superduper.company.io/dev/api/v1/print-forms/781b710f-99a6-40df-b202-d55fa624b285?recordId=38ab9812-9bba-4eb8-86d0-8f352cd0229c")]
    public async Task ConstructDocumentUrl_ShouldReturn_ValidPdfUrl(string printFormId, string recordId, string baseSysSettingUrl, string correctUrl)
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .With(x => x.Id, new Guid(printFormId))
            .Create();
        _dbContext.Setup(sysModuleReport);
        var contract = _fixture.Build<Contract>()
            .With(x => x.Id, new Guid(recordId))
            .Create();
        _dbContext.Setup(contract);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        _dbContext.Setup(_fixture.Build<PrintFormSetting>().With(x => x.SysModuleReportId, sysModuleReport.Id).Create());
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.PdfApiUrl)).Returns(baseSysSettingUrl);

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contract.Id, DbConst.Files.Extensions.Pdf);

        // assert
        _dbContext.Documents.First().Files.First().Name.Should().Be(correctUrl);
    }

    [Theory]
    [InlineData("781b710f-99a6-40df-b202-d55fa624b285", "38ab9812-9bba-4eb8-86d0-8f352cd0229c",
        "https://company.creatio.com",
        "https://company.creatio.com/0/api/public/print-forms/781b710f-99a6-40df-b202-d55fa624b285?recordId=38ab9812-9bba-4eb8-86d0-8f352cd0229c")]
    [InlineData("781b710f-99a6-40df-b202-d55fa624b285", "38ab9812-9bba-4eb8-86d0-8f352cd0229c",
        "https://superduper-bpmonline.com.ua/company/dev/",
        "https://superduper-bpmonline.com.ua/company/dev/0/api/public/print-forms/781b710f-99a6-40df-b202-d55fa624b285?recordId=38ab9812-9bba-4eb8-86d0-8f352cd0229c")]
    public async Task ConstructDocumentUrl_ShouldReturn_ValidSiteUrl(string printFormId, string recordId, string baseSysSettingUrl, string correctUrl)
    {
        // arrange
        var schemaId = Guid.NewGuid();
        var sysModuleReport = _fixture.Build<SysModuleReport>()
            .With(x => x.SysEntitySchemaId, schemaId)
            .With(x => x.Id, new Guid(printFormId))
            .Create();
        _dbContext.Setup(sysModuleReport);
        var contract = _fixture.Build<Contract>()
            .With(x => x.Id, new Guid(recordId))
            .Create();
        _dbContext.Setup(contract);
        var printFormDocumentType = _fixture.Build<PrintFormDocumentType>()
            .With(x => x.SysModuleReportId, sysModuleReport.Id)
            .Create();
        _dbContext.Setup(printFormDocumentType);
        _dbContext.Setup(_fixture.Build<PrintFormSetting>().With(x => x.SysModuleReportId, sysModuleReport.Id).Create());
        _mockEntitySchemaManager.Setup(x => x.GetSchemaById(schemaId).Name).Returns("Contract");
        _mockSysSettingsService.Setup(x => x.GetValue<string>(SysSettingsConst.SiteUrl)).Returns(baseSysSettingUrl);

        // act
        await _sut.PreparePrintFormDocumentAsync(sysModuleReport.Id, contract.Id, Guid.NewGuid());

        // assert
        _dbContext.Documents.First().Files.First().Name.Should().Be(correctUrl);
    }
}
