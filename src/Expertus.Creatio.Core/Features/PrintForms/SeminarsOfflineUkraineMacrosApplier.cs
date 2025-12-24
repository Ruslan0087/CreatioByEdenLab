using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PrintForms;

public class SeminarsOfflineUkraineMacrosApplier : BaseOrderSettingsPrintFormMacrosApplier
{
    private readonly IDbContext _dbContext;

    public SeminarsOfflineUkraineMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<SeminarsOfflineUkraineMacrosApplier> logger)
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
                     DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.StampVisible,
                     DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.SignatureVisible
                 })
        {
            sourceFile = await ReplaceImageAsync(
                contract.OrderId.Value,
                contract.OurDetailsId.Value,
                imageSettingId,
                sourceFile,
                DbConst.SysModuleReports.SeminarsOfflineUkraineContract);
        }

        return sourceFile;
    }

    protected override string GetAccountBillingInfoFileTagName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.StampVisible =>
                SysFileTagsConst.AccountBillingInfo.Stamp,
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.SignatureVisible =>
                SysFileTagsConst.AccountBillingInfo.Signature,
            _ => string.Empty
        };
    }

    protected override string GetImageTemplateName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.StampVisible =>
                "stamp_template",
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOfflineUkraineContract.SignatureVisible =>
                "signature_template",
            _ => string.Empty
        };
    }
}
