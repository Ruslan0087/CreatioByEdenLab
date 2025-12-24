using Edenlab.Creatio.Tests.Unit.Sdk.AutoFixture;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Documents;
using Expertus.Creatio.Data.Entities;

namespace Expertus.Creatio.Tests.Entities;

public class DocumentTests
{
    private readonly CreatioFixture _fixture = new();

    [Fact]
    public void CreateContractDocument_Should_CreateDocumentFromContract()
    {
        // arrange
        var contract = _fixture.Build<Contract>().Create();
        var typeId = Guid.NewGuid();
        var printForm = _fixture.Build<SysModuleReport>().Create();
        var orderNumber = "102030";

        var currentDate = new DateTime(2023, 1, 1);

        // act
        var document = Document.CreateContractDocument(contract, typeId, printForm, orderNumber, currentDate);

        // assert
        document.ContractId.Should().Be(contract.Id);
        document.OrderId.Should().Be(contract.BtcOrderId);
        document.ContactId.Should().Be(contract.BtcContactId);
        document.AccountId.Should().Be(contract.AccountId);
        document.OwnerId.Should().Be(contract.OwnerId!.Value);
        document.TypeId.Should().Be(typeId);
        document.EdlTemplateId.Should().Be(printForm.Id);
        document.Number.Should().Be(string.Format(DocumentNumberMasks.PrintFormMask, printForm.Caption, currentDate));
    }

    [Fact]
    public void CreateOrderDocument_Should_CreateDocumentFromOrder()
    {
        // arrange
        var order = _fixture.Build<Order>().Create();
        var typeId = Guid.NewGuid();
        var printForm = _fixture.Build<SysModuleReport>().Create();

        var currentDate = new DateTime(2023, 1, 1);

        // act
        var document = Document.CreateOrderDocument(order, typeId, printForm, currentDate);

        // assert
        document.OrderId.Should().Be(order.Id);
        document.ContactId.Should().Be(order.ContactId);
        document.AccountId.Should().Be(order.AccountId);
        document.OwnerId.Should().Be(order.OwnerId!.Value);
        document.TypeId.Should().Be(typeId);
        document.EdlTemplateId.Should().Be(printForm.Id);
        document.Number.Should().Be(string.Format(DocumentNumberMasks.PrintFormMask, printForm.Caption, currentDate));
    }

    [Fact]
    public void SetIsSettingsModified_Should_SetEdlIsSettingsModified()
    {
        // arrange
        var document = new Document();

        // act
        document.SetIsSettingsModified(true);

        // assert
        document.EdlIsSettingsModified.Should().BeTrue();
    }

    [Fact]
    public void AddLinkFile_ShouldAdd_DocumentFile_ToFiles()
    {
        // arrange
        var document = new Document { Files = new List<DocumentFile>() };
        const string url = "https://example.com";
        var fileExtensionId = Guid.NewGuid();

        // act
        var linkFile = document.AddLinkFile(url, fileExtensionId);

        // assert
        document.Files.Should().ContainSingle().Which.Should().Be(linkFile);
        linkFile.Document.Should().Be(document);
        linkFile.TypeId.Should().Be(DbConst.Files.Types.Link);
        linkFile.Name.Should().Be(url);
        linkFile.EdlFileExtensionId.Should().Be(fileExtensionId);
    }

    [Fact]
    public void AddLinkFile_ShouldReturn_ExistingLinkFile_IfExists()
    {
        // arrange
        var documentFile = new DocumentFile
        {
            Document = null,
            TypeId = DbConst.Files.Types.Link,
            Name = "https://example.com",
            EdlFileExtensionId = Guid.NewGuid()
        };
        var document = new Document
        {
            Files = new List<DocumentFile> { documentFile }
        };

        // act
        var linkFile = document.AddLinkFile(documentFile.Name, documentFile.EdlFileExtensionId.Value);

        // assert
        linkFile.Should().Be(documentFile);
        document.Files.Should().ContainSingle().Which.Should().Be(documentFile);
    }

    [Fact]
    public void CreateContractDocument_Should_CreateDocumentFromOrder_IfGuaranteeCardType()
    {
        // arrange
        var order = _fixture.Build<Order>().Create();
        var typeId = DbConst.Documents.Types.GuaranteeCard;
        var printForm = _fixture.Build<SysModuleReport>().Create();

        var currentDate = new DateTime(2023, 1, 1);

        // act
        var document = Document.CreateOrderDocument(order, typeId, printForm, currentDate);

        // assert
        document.OrderId.Should().Be(order.Id);
        document.ContactId.Should().Be(order.ContactId);
        document.AccountId.Should().Be(order.AccountId);
        document.OwnerId.Should().Be(order.OwnerId!.Value);
        document.TypeId.Should().Be(typeId);
        document.EdlTemplateId.Should().Be(printForm.Id);
        document.Number.Should().Be(string.Format(DocumentNumberMasks.GuaranteeCardPrintFormMask, order.Number));
    }

    [Fact]
    public void CreateContractDocument_Should_CreateDocumentFromContract_IfGuaranteeCardType()
    {
        // arrange
        var contract = _fixture.Build<Contract>().Create();
        var typeId = DbConst.Documents.Types.GuaranteeCard;
        var printForm = _fixture.Build<SysModuleReport>().Create();
        var orderNumber = "102030";

        var currentDate = new DateTime(2023, 1, 1);

        // act
        var document = Document.CreateContractDocument(contract, typeId, printForm, orderNumber, currentDate);

        // assert
        document.ContractId.Should().Be(contract.Id);
        document.OrderId.Should().Be(contract.BtcOrderId);
        document.ContactId.Should().Be(contract.BtcContactId);
        document.AccountId.Should().Be(contract.AccountId);
        document.OwnerId.Should().Be(contract.OwnerId!.Value);
        document.TypeId.Should().Be(typeId);
        document.EdlTemplateId.Should().Be(printForm.Id);
        document.Number.Should().Be(string.Format(DocumentNumberMasks.GuaranteeCardPrintFormMask, orderNumber));
    }
}
