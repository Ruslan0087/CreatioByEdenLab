using Edenlab.Creatio.Abstractions;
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
using Terrasoft.Core;
using Unit = MediatR.Unit;

namespace Expertus.Creatio.Core.Features.Activities.CheckActivityRecallDateTime;

public class CheckActivityRecallDateTimeHandler : IRequestHandler<CheckActivityRecallDateTimeCommand>
{
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly IDateTimeService _dateTimeService;
    private readonly IUserContext _userContext;

    public CheckActivityRecallDateTimeHandler(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        IDateTimeService dateTimeService,
        IUserContext userContext)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
        _dateTimeService = dateTimeService;
        _userContext = userContext;
    }

    public async Task<Unit> Handle(CheckActivityRecallDateTimeCommand request, CancellationToken cancellationToken)
    {
        var activity = await _dbContext.Activities
            .Include(x => x.Lead)
            .ThenInclude(x => x!.BtcLeadCampaign)
            .FindAsync(request.ActivityId, cancellationToken: cancellationToken);

        if (activity is null)
        {
            throw new EntityNotFoundException(nameof(Activity), request.ActivityId);
        }

        if (activity.Lead is null)
        {
            throw new BusinessException(_localizationStorage.Get("activities.calls.no_lead"), ErrorCodes.ActivityCallNoLead);
        }

        if (activity.Lead.BtcLeadCampaign is null)
        {
            throw new BusinessException(_localizationStorage.Get("activities.calls.no_campaign"), ErrorCodes.ActivityCallLeadNoCampaign);
        }

        ValidateByCampaign(request.NewDateTime, activity.Lead.BtcLeadCampaign);
        await ValidateByLeadAsync(request.NewDateTime, activity.Lead);

        return Unit.Value;
    }

    private void ValidateByCampaign(DateTime newDateTime, BtcMcferCampaign campaign)
    {
        var campaignStart = ConvertLocalTimeToUniversal(newDateTime, campaign.BtcStartHour, campaign.BtcStartMinutes);
        var campaignFinish = ConvertLocalTimeToUniversal(newDateTime, campaign.BtcFinishHour, campaign.BtcFinishMinutes);

        if (newDateTime >= campaignStart && newDateTime <= campaignFinish)
        {
            return;
        }

        var message = string.Format(_localizationStorage.Get("activities.calls.time_not_within_campaign"), campaignStart, campaignFinish);
        throw new BusinessException(message, ErrorCodes.ActivityCallTimeNotWithinCampaign);
    }

    private async Task ValidateByLeadAsync(DateTime newDateTime, Lead lead)
    {
        var leadTypes = new[]
        {
            DbConst.Leads.Types.NewSales,
            DbConst.Leads.Types.IncomingSales,
            DbConst.Leads.Types.SubscriptionRenewal,
            DbConst.Leads.Types.Receivables
        };

        if (lead.LeadTypeId is null || !leadTypes.Contains(lead.LeadTypeId.Value))
        {
            return;
        }

        if (newDateTime <= _dateTimeService.UtcNow)
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.date_less_current_date"),
                ErrorCodes.ActivityCallDateLessCurrentDate);
        }

        if (lead.LeadTypeId == DbConst.Leads.Types.SubscriptionRenewal || lead.LeadTypeId == DbConst.Leads.Types.Receivables)
        {
            if (newDateTime > _dateTimeService.UtcNow.AddDays(14))
            {
                throw new BusinessException(
                    _localizationStorage.Get("activities.calls.date_greater_two_weeks"),
                    ErrorCodes.ActivityCallDateGreaterTwoWeeks);
            }

            return;
        }

        var status = await _dbContext.LeadQualifyStatuses
            .OrderByDescending(x => x.StartDate)
            .FirstOrDefaultAsync(x => x.LeadId == lead.Id &&
                x.QualifyStatusId == DbConst.Leads.QualifyStatuses.New);

        if (status?.StartDate is null)
        {
            return;
        }

        var daysWhenLeadAlive = status.StartDate.Value.AddDays(lead.BtcLeadCampaign!.BtcCampaniaLifeTime);

        if (daysWhenLeadAlive < newDateTime)
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.date_exceed_lead_lifetime"),
                ErrorCodes.ActivityCallDateExceedLeadLifetime);
        }

        if (daysWhenLeadAlive > newDateTime && newDateTime > _dateTimeService.UtcNow.AddDays(14))
        {
            throw new BusinessException(
                _localizationStorage.Get("activities.calls.date_greater_two_weeks"),
                ErrorCodes.ActivityCallDateGreaterTwoWeeks);
        }
    }

    private DateTime ConvertLocalTimeToUniversal(DateTime newDateTime, int hours, int minutes)
    {
        var localDateTime = TimeZoneInfo.ConvertTimeFromUtc(
            newDateTime,
            TimeZoneUtilities.GetTimeZoneInfo(_userContext.CurrentUser.TimeZoneId));
        var campaignDate = localDateTime.Date.AddHours(hours).AddMinutes(minutes);
        return campaignDate.ToUniversalTime();
    }
}
