using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Exceptions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Core.Features.Activities.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Features.Activities.Handlers;

public class CreateLeadFromIncomingCallActivityHandler : IRequestHandler<CreateLeadFromIncomingCallActivityCommand, Guid>
{
    private const string CacheKeyPattern = "SkipCreatingLeadActivity:{0}";
    private readonly IDbContext _dbContext;
    private readonly IDistributedCache _distributedCache;
    private readonly ILocalizationStorage _localizationStorage;

    public CreateLeadFromIncomingCallActivityHandler(
        IDbContext dbContext,
        IDistributedCache distributedCache,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _distributedCache = distributedCache;
        _localizationStorage = localizationStorage;
    }

    public async Task<Guid> Handle(CreateLeadFromIncomingCallActivityCommand request, CancellationToken cancellationToken)
    {
        var activity = await FetchActivityAsync(request.ActivityId, cancellationToken);
        if (activity is null)
        {
            throw new EntityNotFoundException(nameof(Activity), request.ActivityId);
        }

        var call = await FetchIncomingCallAsync(request.ActivityId, cancellationToken);

        var lead = new Lead
        {
            Id = Guid.NewGuid(),
            LeadTypeId = await FetchLeadTypeIdAsync(call?.EdlCallCenterNumber, cancellationToken),
            OwnerId = activity.OwnerId,
            MobilePhone = call?.CallerId,
            BtcLeadCampaignId = activity.BtcMcferCampaignId,
            QualifyStatusId = DbConst.Leads.QualifyStatuses.New,
            InformationSourceId = DbConst.Leads.InformationSources.IncomingCall,
            LeadName = GetLeadName(call, activity.Contact?.Name)
        };
        lead.EnrichWithAccount(activity.Account);
        lead.EnrichWithContact(activity.Contact);
        lead.SetCampaign(activity.BtcMcferCampaign);

        _dbContext.Leads.Add(lead);
        activity.Lead = lead;

        if (activity.BtcResultTypeId != DbConst.Activities.Calls.Results.Types.Missed)
        {
            await CacheSkipCreatingLeadActivityAsync(lead.Id, cancellationToken);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);

        return lead.Id;
    }

    private async Task<Activity?> FetchActivityAsync(Guid activityId, CancellationToken ct)
    {
        return await _dbContext.Activities
            .Include(x => x.Contact)
            .Include(x => x.Lead)
            .Include(x => x.Account)
            .Include(x => x.BtcMcferCampaign)
            .FirstOrDefaultAsync(x => x.Id == activityId, ct);
    }

    private async Task<Call?> FetchIncomingCallAsync(Guid activityId, CancellationToken ct)
    {
        return await _dbContext.Calls
            .AsNoTracking()
            .Include(x => x.Contact)
            .Where(x => x.ActivityId == activityId)
            .FirstOrDefaultAsync(ct);
    }

    private async Task<Guid?> FetchLeadTypeIdAsync(string? phoneNumber, CancellationToken ct)
    {
        return phoneNumber is null ? default : await _dbContext.IncomingCallPhoneNumberLeadTypes
            .AsNoTracking()
            .Where(x => x.Number!.Number == phoneNumber)
            .Select(x => x.LeadTypeId)
            .FirstOrDefaultAsync(ct);
    }

    private async Task CacheSkipCreatingLeadActivityAsync(Guid leadId, CancellationToken cancellationToken)
    {
        var key = string.Format(CacheKeyPattern, leadId);
        if (await _distributedCache.GetAsync<bool>(key, cancellationToken: cancellationToken))
        {
            await _distributedCache.RemoveAsync(key, cancellationToken);
        }

        await _distributedCache.SetAsync(
            key,
            true,
            cacheOptions: new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5) },
            cancellationToken: cancellationToken);
    }

    private string GetLeadName(Call? call, string? contactName)
    {
        return string.Format(
            _localizationStorage.Get("activities.lead_from_incoming_call_name_mask"),
            call?.EdlCallCenterNumber,
            contactName ?? call?.CallerId);
    }
}
