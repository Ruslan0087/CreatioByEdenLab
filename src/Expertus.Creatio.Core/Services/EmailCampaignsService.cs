using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework;
using Edenlab.Creatio.Scheduler;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Core.Jobs;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Esputnik;
using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Common.Json;
using Terrasoft.Core.Entities;
using Terrasoft.Nui.ServiceModel.Extensions;

namespace Expertus.Creatio.Core.Services;

public class EmailCampaignsService : IEmailCampaignsService
{
    private readonly IDbContext _dbContext;
    private readonly IEsputnikService _esputnikService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ISchedulerService _schedulerService;
    private readonly ILogger<EmailCampaignsService> _logger;
    private readonly IUserContext _userContext;
    private const int QueryChunkSize = 5000;
    private const int RequestChunkSize = 1000;
    private const int DelayMilliseconds = 1000;

    public EmailCampaignsService(
        IDbContext dbContext,
        IEsputnikService esputnikService,
        IDateTimeService dateTimeService,
        ISchedulerService schedulerService,
        ILogger<EmailCampaignsService> logger,
        IUserContext userContext)
    {
        _dbContext = dbContext;
        _esputnikService = esputnikService;
        _dateTimeService = dateTimeService;
        _schedulerService = schedulerService;
        _logger = logger;
        _userContext = userContext;
    }

    public void ScheduleCampaign(Guid campaignId, string campaignName, DateTime startDate)
    {
        _schedulerService.ScheduleOneTimeJob<StartEmailCampaignJob>(
            new DateTimeOffset(startDate),
            jobName: $"EmailCampaign_{campaignId}",
            jobGroup: "Campaigns",
            new Dictionary<string, object>
            {
                ["CampaignId"] = campaignId.ToString()
            });

        _logger.LogInformation(
            "Email campaign {Name} job scheduled to run at {StartDate}",
            campaignName,
            startDate);
    }

    public void CancelCampaign(Guid campaignId, string campaignName)
    {
        _schedulerService.CancelJob<StartEmailCampaignJob>($"EmailCampaign_{campaignId}", "Campaigns");

        _logger.LogInformation(
            "Email campaign {Name} job cancelled",
            campaignName);
    }

    public async Task StartCampaignAsync(Guid campaignId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting Email campaign {@CampaignId} processing", campaignId);

        var campaign = await FetchCampaignAsync(campaignId, cancellationToken);
        var resultCampaignStatuses = new List<Guid>();

        try
        {
            var audience = await FetchCampaignAudienceAsync(campaign);

            while (audience.Count > 0)
            {
                resultCampaignStatuses.Add(await ExecuteAudienceBatchAsync(campaign, audience, cancellationToken));
                audience = await FetchCampaignAudienceAsync(campaign);
            }
        }
        catch (TaskCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occured while sending templated emails by {@CampaignId} campaign", campaignId);
            resultCampaignStatuses.Add(DbConst.EmailCampaigns.Statuses.Failed);
        }

        _dbContext.EmailCampaigns.Attach(campaign);
        campaign.EndDate = _dateTimeService.UtcNow;
        campaign.StatusId = resultCampaignStatuses.Exists(x => x == DbConst.EmailCampaigns.Statuses.Failed)
            ? DbConst.EmailCampaigns.Statuses.Failed
            : DbConst.EmailCampaigns.Statuses.Sent;

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<Guid> ExecuteAudienceBatchAsync(
        EdlEmailCampaign campaign,
        List<(string Email, EdlEmailCampaignAudience Audience)> audience,
        CancellationToken cancellationToken = default)
    {
        if (audience.Count == 0)
        {
            _logger.LogInformation("No audience found for campaign {@CampaignId}. Esputnik sending skipped", campaign.Id);
            return DbConst.EmailCampaigns.Statuses.Sent;
        }

        _dbContext.EmailCampaignAudiences.AddRange(audience.Select(x => x.Audience));

        var result = (await SendTemplatedEmailsAsync(campaign, audience, cancellationToken)).ToList();

        var resultAudiences = result.SelectMany(x => x.Audience ?? Enumerable.Empty<EsputnikEmailContact>());
        foreach (var resultAudience in resultAudiences)
        {
            var audienceRecord = audience.Find(x => x.Audience.Id == resultAudience.AudienceId);
            audienceRecord.Audience.Status = resultAudience.Status;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        return result.Exists(x => x.Status == EsputnikTemplatedEmailStatus.Failed)
            ? DbConst.EmailCampaigns.Statuses.Failed : DbConst.EmailCampaigns.Statuses.Sent;
    }

    private async Task<EdlEmailCampaign> FetchCampaignAsync(Guid campaignId, CancellationToken cancellationToken)
    {
        var campaign = await _dbContext.EmailCampaigns
            .AsNoTracking()
            .Include(x => x.EsputnikAccount)
            .FirstOrDefaultAsync(x => x.Id == campaignId, cancellationToken);
        if (campaign is null)
        {
            _logger.LogWarning("Unable to find campaign for sending by {@Id}", campaignId);
            throw new EntityNotFoundException(nameof(EdlEmailCampaign), campaignId);
        }

        return campaign;
    }

    private async Task<List<(string Email, EdlEmailCampaignAudience Audience)>> FetchCampaignAudienceAsync(
        EdlEmailCampaign campaign)
    {
        var stopwatch = Stopwatch.StartNew();
        var contacts = await FindContactsAsync(campaign);
        var audience = contacts.Select(x => (x.GetTypedColumnValue<string>("Email"), new EdlEmailCampaignAudience
        {
            ContactId = x.PrimaryColumnValue,
            EmailCampaignId = campaign.Id
        })).ToList();

        stopwatch.Stop();
        _logger.LogInformation(
            "Email campaign {@CampaignId} contacts search found {@RecordsCount} records and took {@TotalMs} milliseconds",
            campaign.Id,
            audience.Count,
            stopwatch.ElapsedMilliseconds);
        return audience;
    }

    private async Task<EntityCollection> FindContactsAsync(EdlEmailCampaign campaign)
    {
        var esq = new EntitySchemaQuery(_userContext.Connection.EntitySchemaManager, "Contact")
        {
            UseAdminRights = false,
            PrimaryQueryColumn =
            {
                IsAlwaysSelect = true
            },
            RowCount = QueryChunkSize
        };
        esq.AddColumn("Email");

        var filterFromCampaign = !string.IsNullOrEmpty(campaign.Filter)
            ? Json.Deserialize<Terrasoft.Nui.ServiceModel.DataContract.Filters>(campaign.Filter!)
            : null;
        if (filterFromCampaign is not null)
        {
            var filterItem = filterFromCampaign.BuildEsqFilter(filterFromCampaign.RootSchemaName, _userContext.Connection);
            esq.Filters.Add(filterItem);
        }

        esq.Filters.Add(esq.CreateFilterWithParameters(
            FilterComparisonType.Equal,
            "[EdlDirectionInContact:Contact:Id].Direction.[EdlEsputnikAccountDirection:Direction:Id].EsputnikAccount",
            campaign.EsputnikAccountId));

        var notExistsFilter = esq.CreateNotExistsFilter("[EdlEmailCampaignAudience:Contact:Id].Id");
        var notExistsSubQuery = notExistsFilter.RightExpressions[0].SubQuery;
        var campaignFilter = notExistsSubQuery.CreateFilterWithParameters(
            FilterComparisonType.Equal, "EmailCampaign", campaign.Id);
        notExistsSubQuery.Filters.Add(campaignFilter);
        esq.Filters.Add(notExistsFilter);

        if (campaign.IsForSubscribersOnly)
        {
            esq.Filters.Add(esq.CreateFilterWithParameters(
                FilterComparisonType.Equal,
                "[EdlDirectionInContact:Contact:Id].IsSubscribedToEmailNewsletter",
                true));
        }

        return await esq.GetEntityCollectionAsync(_userContext.Connection);
    }

    private async Task<IEnumerable<EsputnikTemplatedEmailResult>> SendTemplatedEmailsAsync(
        EdlEmailCampaign campaign,
        IEnumerable<(string Email, EdlEmailCampaignAudience Audience)> audience,
        CancellationToken cancellationToken)
    {
        var audiencePartitions = audience.Chunk(RequestChunkSize);
        var tasks = audiencePartitions.Select(CallSendTemplatedEmailsAsync);
        var results = await Task.WhenAll(tasks);
        await Task.Delay(DelayMilliseconds, cancellationToken);

        return results;

        async Task<EsputnikTemplatedEmailResult> CallSendTemplatedEmailsAsync(
            IEnumerable<(string Email, EdlEmailCampaignAudience Audience)> audiencePart)
        {
            return await _esputnikService.SendTemplatedEmailsAsync(
                new EsputnikTemplatedEmail(
                    campaign.EsputnikTemplate!,
                    new EsputnikAccount(campaign.EsputnikAccount!.Id, campaign.EsputnikAccount!.Name!),
                    audiencePart.Select(x => new EsputnikEmailContact(x.Audience.ContactId!.Value, x.Audience.Id, x.Email))),
                cancellationToken);
        }
    }
}
