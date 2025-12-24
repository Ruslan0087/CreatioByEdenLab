using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.SchemaManagers;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class DocumentsService : IDocumentsService
{
    private readonly IDbContext _dbContext;
    private readonly IEntitySchemaManager _schemaManager;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IPrintFormSettingsRepository _printFormSettingsRepository;

    public DocumentsService(
        IDbContext dbContext,
        IEntitySchemaManager schemaManager,
        ISysSettingsService sysSettingsService,
        IDateTimeService dateTimeService,
        IPrintFormSettingsRepository printFormSettingsRepository)
    {
        _dbContext = dbContext;
        _schemaManager = schemaManager;
        _sysSettingsService = sysSettingsService;
        _dateTimeService = dateTimeService;
        _printFormSettingsRepository = printFormSettingsRepository;
    }

    public async Task PreparePrintFormDocumentAsync(
        Guid printFormId,
        Guid recordId,
        Guid fileExtensionId,
        CancellationToken cancellationToken = default)
    {
        var sysModuleReport = await _dbContext.SysModuleReports
            .AsNoTracking()
            .WithCulture(DbConst.SysCultures.UA)
            .FirstOrDefaultAsync(x => x.Id == printFormId, cancellationToken);
        if (sysModuleReport?.SysEntitySchemaId is null)
        {
            throw new BusinessException($"SysEntitySchemaId is not provided in SysModuleReport with {printFormId}");
        }

        var schemaName = _schemaManager.GetSchemaById(sysModuleReport.SysEntitySchemaId.Value).Name;
        switch (schemaName)
        {
            case nameof(Contract):
                await PrepareContractDocumentAsync(sysModuleReport, recordId, fileExtensionId, cancellationToken);
                break;
            case nameof(Order):
                await PrepareOrderDocumentAsync(sysModuleReport, recordId, fileExtensionId, cancellationToken);
                break;
            default:
                throw new NotImplementedException();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task PrepareContractDocumentAsync(
        SysModuleReport printForm,
        Guid recordId,
        Guid fileExtensionId,
        CancellationToken cancellationToken)
    {
        var contract = await FindContractAsync(recordId, cancellationToken);
        if (contract is null)
        {
            throw new EntityNotFoundException(nameof(Contract), recordId);
        }

        var documentTypeId = await FindDocumentTypeIdAsync(printForm.Id);
        if (documentTypeId == Guid.Empty)
        {
            throw new BusinessException($"Document type is not provided for printing form with {printForm.Id}");
        }

        var document = await CreateOrUpdateContractDocumentAsync(contract, printForm, documentTypeId, cancellationToken);
        var url = ConstructDocumentUrl(fileExtensionId, printForm.Id, recordId);
        document.AddLinkFile(url, fileExtensionId);
    }

    private async Task PrepareOrderDocumentAsync(
        SysModuleReport printForm,
        Guid recordId,
        Guid fileExtensionId,
        CancellationToken cancellationToken)
    {
        var order = await FindOrderAsync(recordId, cancellationToken);
        if (order is null)
        {
            throw new EntityNotFoundException(nameof(Order), recordId);
        }

        var documentTypeId = await FindDocumentTypeIdAsync(printForm.Id);
        if (documentTypeId == Guid.Empty)
        {
            throw new BusinessException($"Document type is not provided for printing form with {printForm.Id}");
        }

        var document = await CreateOrUpdateOrderDocumentAsync(order, printForm, documentTypeId, cancellationToken);
        var url = ConstructDocumentUrl(fileExtensionId, printForm.Id, recordId);
        document.AddLinkFile(url, fileExtensionId);
    }

    private async Task<Contract?> FindContractAsync(Guid contractId, CancellationToken cancellationToken)
    {
        return await _dbContext.Contracts
            .AsNoTracking()
            .Include(x => x.Order!.BtcOrganization)
            .FirstOrDefaultAsync(x => x.Id == contractId, cancellationToken);
    }

    private async Task<Order?> FindOrderAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Account)
            .Include(x => x.BtcOrganization)
            .FirstOrDefaultAsync(x => x.Id == orderId, cancellationToken);
    }

    private async Task<Document> CreateOrUpdateContractDocumentAsync(Contract contract, SysModuleReport printForm, Guid documentTypeId, CancellationToken ct)
    {
        var order = await _dbContext.Orders
            .AsNoTracking()
            .Include(x => x.Account)
            .Where(x => x.Id == contract.BtcOrderId!.Value)
            .FirstOrDefaultAsync(cancellationToken: ct);
        var document = await FindContractDocumentAsync(contract, documentTypeId, printForm.Id, ct) ??
            CreateContractDocument(contract, documentTypeId, printForm, order?.Number);
        var isBudgetary = order?.Account?.BtcBudget ?? false;
        var isChanged = await _printFormSettingsRepository.IsOrderValuesChangedAsync(contract.BtcOrderId!.Value, printForm.Id, isBudgetary);
        document.SetIsSettingsModified(isChanged);
        return document;
    }

    private async Task<Document> CreateOrUpdateOrderDocumentAsync(Order order, SysModuleReport printForm, Guid documentTypeId, CancellationToken ct)
    {
        var document = await FindOrderDocumentAsync(order.Id, documentTypeId, printForm.Id, ct) ??
            CreateOrderDocument(order, documentTypeId, printForm);
        var isBudgetary = order.Account?.BtcBudget ?? false;
        var isChanged = await _printFormSettingsRepository.IsOrderValuesChangedAsync(order.Id, printForm.Id, isBudgetary);
        document.SetIsSettingsModified(isChanged);
        return document;
    }

    private async Task<Document?> FindContractDocumentAsync(Contract contract, Guid typeId, Guid templateId, CancellationToken ct)
    {
        return await _dbContext.Documents
            .Include(x => x.Files)
            .FirstOrDefaultAsync(
                x => x.OrderId == contract.BtcOrderId && x.ContractId == contract.Id && x.TypeId == typeId &&
                    x.EdlTemplateId == templateId,
                cancellationToken: ct);
    }

    private async Task<Document?> FindOrderDocumentAsync(Guid orderId, Guid typeId, Guid templateId, CancellationToken ct)
    {
        return await _dbContext.Documents
            .Include(x => x.Files)
            .FirstOrDefaultAsync(
                x => x.OrderId == orderId && x.TypeId == typeId && x.ContractId == null &&
                    x.EdlTemplateId == templateId,
                cancellationToken: ct);
    }

    private Document CreateContractDocument(Contract contract, Guid typeId, SysModuleReport printForm, string? orderNumber)
    {
        var document = Document.CreateContractDocument(contract, typeId, printForm, orderNumber, _dateTimeService.UserTime);
        _dbContext.Documents.Add(document);
        return document;
    }

    private Document CreateOrderDocument(Order order, Guid typeId, SysModuleReport printForm)
    {
        var document = Document.CreateOrderDocument(order, typeId, printForm, _dateTimeService.UserTime);
        _dbContext.Documents.Add(document);
        return document;
    }

    private string ConstructDocumentUrl(Guid fileExtensionId, Guid printFormId, Guid recordId)
    {
        var sysSettingName = fileExtensionId == DbConst.Files.Extensions.Pdf
            ? SysSettingsConst.PdfApiUrl
            : SysSettingsConst.SiteUrl;
        var baseUrl = _sysSettingsService.GetValue<string>(sysSettingName);
        if (string.IsNullOrEmpty(baseUrl))
        {
            throw new BusinessException($"SysSetting {sysSettingName} value is empty.");
        }

        var relativeUrl = fileExtensionId == DbConst.Files.Extensions.Pdf
            ? $"api/v1/print-forms/{printFormId}?recordId={recordId}"
            : $"0/api/public/print-forms/{printFormId}?recordId={recordId}";
        return Uri.TryCreate(new Uri(baseUrl), relativeUrl, out var result)
            ? result.AbsoluteUri
            : throw new BusinessException("Failed to construct document link");
    }

    private async Task<Guid> FindDocumentTypeIdAsync(Guid printFormId)
    {
        return await _dbContext.PrintFormDocumentTypes
            .Where(x => x.SysModuleReportId == printFormId)
            .Select(x => x.DocumentTypeId)
            .FirstOrDefaultAsync();
    }
}
