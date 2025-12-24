using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PrintForms;

public class SeminarsOfflineMacrosApplier : BaseOrderSettingsPrintFormMacrosApplier
{
    private readonly IDbContext _dbContext;

    public SeminarsOfflineMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<SeminarsOfflineMacrosApplier> logger)
        : base(wordService, dbContext, userContext, logger)
    {
        _dbContext = dbContext;
    }

    public override async Task<byte[]> Apply(Guid recordId, byte[] sourceFile)
    {
        var contract = (await _dbContext.Contracts
            .Select(x => new
            {
                OrderId = x.BtcOrderId,
                OurDetailsId = x.BtcOrder!.BtcOurDetailsId
            })
            .FindAsync(recordId))!;

        if (contract.OrderId is null || contract.OurDetailsId is null)
        {
            return sourceFile;
        }

        foreach (var imageSettingId in new[]
                 {
                     DbConst.PrintFormSettings.SeminarsOfflineContract.StampVisible,
                     DbConst.PrintFormSettings.SeminarsOfflineContract.SignatureVisible
                 })
        {
            sourceFile = await ReplaceImageAsync(
                contract.OrderId.Value,
                contract.OurDetailsId.Value,
                imageSettingId,
                sourceFile,
                DbConst.SysModuleReports.SeminarsOfflineContract);
        }

        return sourceFile;
    }

    protected override string GetAccountBillingInfoFileTagName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineContract.StampVisible =>
                SysFileTagsConst.AccountBillingInfo.Stamp,
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineContract.SignatureVisible =>
                SysFileTagsConst.AccountBillingInfo.Signature,
            _ => string.Empty
        };
    }

    protected override string GetImageTemplateName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineContract.StampVisible =>
                "stamp_template",
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineContract.SignatureVisible =>
                "signature_template",
            _ => string.Empty
        };
    }
}
