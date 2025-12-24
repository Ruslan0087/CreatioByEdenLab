using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class CampaignParameterInMailingInterceptor : BaseEntityInterceptor<EdlCampaignParameterInMailing>
{
    private readonly ILiveUpdatesService _liveUpdatesService;
    public CampaignParameterInMailingInterceptor(ILiveUpdatesService liveUpdatesService)
    {
        _liveUpdatesService = liveUpdatesService;
    }

    public override ValueTask BeforeInsertAsync(EdlCampaignParameterInMailing entity)
    {
        entity.SetMailingId();

        return default;
    }

    public override async ValueTask AfterSaveAsync(EdlCampaignParameterInMailing entity)
    {
        await _liveUpdatesService.Send("SetCampaignParameters", new
        {
            value = entity.Id,
            displayValue = entity.MailingId
        });
    }
}
