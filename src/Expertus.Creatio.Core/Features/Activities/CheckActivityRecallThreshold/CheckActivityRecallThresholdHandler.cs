using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Activities.CheckActivityRecallThreshold;

public class CheckActivityRecallThresholdHandler : IRequestHandler<CheckActivityRecallThresholdCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;

    public CheckActivityRecallThresholdHandler(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
    }

    public async Task<Unit> Handle(CheckActivityRecallThresholdCommand request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.Activities
            .Include(x => x.Lead!.BtcLeadCampaign)
            .FindAsync(request.ActivityId, cancellationToken);
        if (activity is null)
        {
            throw new EntityNotFoundException(nameof(Activity), request.ActivityId);
        }

        if (activity.Lead is null)
        {
            throw new EntityNotFoundException(nameof(Lead), Guid.Empty);
        }

        if (activity.Lead.BtcLeadCampaign is null)
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.no_campaign"),
                ErrorCodes.ActivityCallLeadNoCampaign);
        }

        var activityCount = await _dbContext.Activities
            .Where(x => x.LeadId == activity.Lead.Id &&
                        x.BtcResultTypeId == request.CallResultTypeId)
            .CountAsync(cancellationToken);

        var maxNoCall = activity.Lead.BtcLeadCampaign!.BtcMaxNoCall;
        var maxRepeatedCall = activity.Lead.BtcLeadCampaign!.BtcMaxReapeatedCall;

        if (activityCount >= maxNoCall && request.NoCall)
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.no_call_threshold"),
                ErrorCodes.ActivityCallNoCallThreshold);
        }

        if (activityCount >= maxRepeatedCall && !request.NoCall)
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.recall_threshold"),
                ErrorCodes.ActivityCallRecallThreshold);
        }

        return Unit.Value;
    }
}
