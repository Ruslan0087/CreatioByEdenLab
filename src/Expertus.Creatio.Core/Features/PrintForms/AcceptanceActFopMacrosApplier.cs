using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PrintForms;

public class AcceptanceActFopMacrosApplier : BaseOrderSettingsPrintFormMacrosApplier
{
    private readonly IDbContext _dbContext;

    public AcceptanceActFopMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<AcceptanceActFopMacrosApplier> logger)
        : base(wordService, dbContext, userContext, logger)
    {
        _dbContext = dbContext;
    }

    public override async Task<byte[]> Apply(Guid recordId, byte[] sourceFile)
    {
        var orderData = await _dbContext.Contracts
            .Where(x => x.Id == recordId)
            .Select(x => new
            {
                x.BtcOrderId,
                x.BtcOrder!.BtcOurDetailsId
            })
            .FirstOrDefaultAsync();

        if (orderData?.BtcOrderId is null || orderData.BtcOurDetailsId is null)
        {
            return sourceFile;
        }

        foreach (var imageSettingId in new[] { DbConst.PrintFormSettings.AcceptanceActFop.StampVisible, DbConst.PrintFormSettings.AcceptanceActFop.SignatureVisible })
        {
            sourceFile = await ReplaceImageAsync(
                orderData.BtcOrderId.Value,
                orderData.BtcOurDetailsId.Value,
                imageSettingId,
                sourceFile,
                DbConst.SysModuleReports.AcceptanceActFop);
        }

        return sourceFile;
    }

    protected override string GetAccountBillingInfoFileTagName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.AcceptanceActFop.StampVisible => SysFileTagsConst.AccountBillingInfo.Stamp,
            _ when imageSettingId == DbConst.PrintFormSettings.AcceptanceActFop.SignatureVisible => SysFileTagsConst.AccountBillingInfo.Signature,
            _ => string.Empty
        };
    }

    protected override string GetImageTemplateName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.AcceptanceActFop.StampVisible => "stamp_template",
            _ when imageSettingId == DbConst.PrintFormSettings.AcceptanceActFop.SignatureVisible => "signature_template",
            _ => string.Empty
        };
    }
}
