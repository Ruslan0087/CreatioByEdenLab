using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Features.PrintForms;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Microsoft.Extensions.Logging;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Terrasoft.File;

namespace Expertus.Creatio.Core.Features.PrintForms;

public abstract class BaseOrderSettingsPrintFormMacrosApplier : IPrintFormMacrosApplier
{
    private readonly ILogger<BaseOrderSettingsPrintFormMacrosApplier> _logger;
    private readonly IWordService _wordService;
    private readonly IDbContext _dbContext;
    private readonly IUserContext _userContext;

    protected BaseOrderSettingsPrintFormMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<BaseOrderSettingsPrintFormMacrosApplier> logger)
    {
        _wordService = wordService;
        _dbContext = dbContext;
        _userContext = userContext;
        _logger = logger;
    }

    public abstract Task<byte[]> Apply(Guid recordId, byte[] sourceFile);

    protected abstract string GetAccountBillingInfoFileTagName(Guid imageSettingId);

    protected abstract string GetImageTemplateName(Guid imageSettingId);

    protected async Task<byte[]> ReplaceImageAsync(Guid orderId, Guid accountBillingInfoId, Guid imageSettingId, byte[] sourceFile, Guid sysModuleReportId)
    {
        try
        {
            var isImageVisible = await GetSettingValueAsync(orderId, imageSettingId, sysModuleReportId);
            if (!isImageVisible)
            {
                return sourceFile;
            }

            using var sourceImageStream = await GetImageStreamAsync(accountBillingInfoId, GetAccountBillingInfoFileTagName(imageSettingId));
            if (sourceImageStream is null)
            {
                return sourceFile;
            }

            using var fileStream = new MemoryStream();
            fileStream.Write(sourceFile, 0, sourceFile.Length);
            using var imageStream = new MemoryStream();
            await sourceImageStream.CopyToAsync(imageStream);

            var processedFile = await _wordService.ReplaceImageByTagAsync(fileStream, GetImageTemplateName(imageSettingId), imageStream);
            return processedFile ?? sourceFile;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An error occurred while replacing image with {@Setting} setting for {@TemplateId} SysModuleReport, {@OrderId} orderId",
                imageSettingId,
                sysModuleReportId,
                orderId);
            return sourceFile;
        }
    }

    private async Task<bool> GetSettingValueAsync(Guid orderId, Guid settingsId, Guid sysModuleReportId)
    {
        var orderPrintFormSettingValue = await _dbContext.OrderPrintFormSettingValues
            .AsNoTracking()
            .Where(x => x.OrderId == orderId &&
                x.SysModuleReportId == sysModuleReportId &&
                x.PrintFormSettingId == settingsId)
            .FirstOrDefaultAsync();

        if (orderPrintFormSettingValue is null)
        {
            _logger.LogWarning("Printing form setting {@SettingId} value not found for order {@OrderId}", settingsId, orderId);
        }

        return orderPrintFormSettingValue?.BooleanValue ?? false;
    }

    private async Task<Stream?> GetImageStreamAsync(Guid accountBillingInfoId, string tag)
    {
        var imageId = await _dbContext.AccountBillingInfoFiles
            .Where(x => x.AccountBillingInfoId == accountBillingInfoId && x.Tag == tag)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();
        if (imageId == Guid.Empty)
        {
            return null;
        }

        var fileLocator = new EntityFileLocator("AccountBillingInfoFile", imageId);
        var file = _userContext.Connection.GetFile(fileLocator);
        return await file.ReadAsync();
    }
}
