using Edenlab.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.PrintForms;

public class SeminarsOnlineMacrosApplier : BaseOrderSettingsPrintFormMacrosApplier
{
    private readonly IDbContext _dbContext;

    public SeminarsOnlineMacrosApplier(
        IWordService wordService,
        IDbContext dbContext,
        IUserContext userContext,
        ILogger<SeminarsOnlineMacrosApplier> logger)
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
                     DbConst.PrintFormSettings.SeminarsOnlineContract.StampVisible,
                     DbConst.PrintFormSettings.SeminarsOnlineContract.SignatureVisible
                 })
        {
            sourceFile = await ReplaceImageAsync(
                contract.OrderId.Value,
                contract.OurDetailsId.Value,
                imageSettingId,
                sourceFile,
                DbConst.SysModuleReports.SeminarsOnlineContract);
        }

        return sourceFile;
    }

    protected override string GetAccountBillingInfoFileTagName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOnlineContract.StampVisible =>
                SysFileTagsConst.AccountBillingInfo.Stamp,
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOnlineContract.SignatureVisible =>
                SysFileTagsConst.AccountBillingInfo.Signature,
            _ => string.Empty
        };
    }

    protected override string GetImageTemplateName(Guid imageSettingId)
    {
        return imageSettingId switch
        {
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOnlineContract.StampVisible =>
                "stamp_template",
            _ when imageSettingId == DbConst.PrintFormSettings.SeminarsOnlineContract.SignatureVisible =>
                "signature_template",
            _ => string.Empty
        };
    }
}
