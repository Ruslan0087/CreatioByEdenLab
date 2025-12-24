using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PrintForms;

public class InvoiceFopMacrosApplier : BaseOrderSettingsPrintFormMacrosApplier
{
    private readonly IDbContext _dbContext;

    public InvoiceFopMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<InvoiceFopMacrosApplier> logger)
        : base(wordService, dbContext, userContext, logger)
    {
        _dbContext = dbContext;
    }

    public override async Task<byte[]> Apply(Guid recordId, byte[] sourceFile)
    {
        var orderData = await _dbContext.Orders
            .Where(x => x.Id == recordId)
            .Select(x => new { x.BtcOurDetailsId })
            .FirstOrDefaultAsync();

        if (orderData?.BtcOurDetailsId is null)
        {
            return sourceFile;
        }

        foreach (var imageSettingId in new[] { DbConst.PrintFormSettings.InvoiceFop.StampVisible, DbConst.PrintFormSettings.InvoiceFop.SignatureVisible })
        {
            sourceFile = await ReplaceImageAsync(recordId, orderData.BtcOurDetailsId.Value, imageSettingId, sourceFile, DbConst.SysModuleReports.InvoiceFop);
        }

        return sourceFile;
    }

    protected override string GetAccountBillingInfoFileTagName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.InvoiceFop.StampVisible => SysFileTagsConst.AccountBillingInfo.Stamp,
            _ when imageSettingId == DbConst.PrintFormSettings.InvoiceFop.SignatureVisible => SysFileTagsConst.AccountBillingInfo.Signature,
            _ => string.Empty
        };
    }

    protected override string GetImageTemplateName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.InvoiceFop.StampVisible => "stamp_template",
            _ when imageSettingId == DbConst.PrintFormSettings.InvoiceFop.SignatureVisible => "signature_template",
            _ => string.Empty
        };
    }
}
