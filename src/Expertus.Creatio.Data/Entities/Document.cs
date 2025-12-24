using Expertus.Creatio.Data.Documents;

namespace Expertus.Creatio.Data.Entities;

public partial record Document
{
    public ICollection<DocumentFile> Files { get; set; } = null!;

    public static Document CreateContractDocument(Contract contract, Guid typeId, SysModuleReport printForm, string? orderNumber, DateTime currentDate)
    {
        var document = new Document
        {
            ContractId = contract.Id,
            OrderId = contract.BtcOrderId,
            ContactId = contract.BtcContactId,
            AccountId = contract.AccountId,
            OwnerId = contract.OwnerId!.Value,
            TypeId = typeId,
            EdlTemplateId = printForm.Id,
            Files = new List<DocumentFile>()
        };

        document.Number = document.ConstructNumber(printForm.Caption, currentDate, orderNumber);
        return document;
    }

    public static Document CreateOrderDocument(Order order, Guid typeId, SysModuleReport printForm, DateTime currentDate)
    {
        var document = new Document
        {
            OrderId = order.Id,
            ContactId = order.ContactId,
            AccountId = order.AccountId,
            OwnerId = order.OwnerId!.Value,
            TypeId = typeId,
            EdlTemplateId = printForm.Id,
            Files = new List<DocumentFile>()
        };
        document.Number = document.ConstructNumber(printForm.Caption, currentDate, order.Number);
        return document;
    }

    public void SetIsSettingsModified(bool isModified)
    {
        EdlIsSettingsModified = isModified;
    }

    public DocumentFile AddLinkFile(string url, Guid fileExtensionId)
    {
        var linkFile = Files.FirstOrDefault(x => x.EdlFileExtensionId == fileExtensionId && x.TypeId == DbConst.Files.Types.Link);
        if (linkFile is not null)
        {
            return linkFile;
        }

        var newLinkFile = new DocumentFile
        {
            Document = this,
            TypeId = DbConst.Files.Types.Link,
            Name = url,
            EdlFileExtensionId = fileExtensionId,
        };
        Files.Add(newLinkFile);
        return newLinkFile;
    }

    private string ConstructNumber(string printFormCaption, DateTime currentDate, string? orderNumber)
    {
        if (TypeId == DbConst.Documents.Types.GuaranteeCard)
        {
            return string.Format(DocumentNumberMasks.GuaranteeCardPrintFormMask, orderNumber);
        }

        return string.Format(DocumentNumberMasks.PrintFormMask, printFormCaption, currentDate);
    }
}
