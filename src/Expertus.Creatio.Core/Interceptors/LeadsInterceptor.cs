using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Core.Features.Contacts.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class LeadsInterceptor : BaseEntityInterceptor<Lead>
{
    private readonly ICampaignEventsLookupRepository _campaignEventsLookupRepository;
    private readonly ICreatioBus _creatioBus;
    private readonly IDbContext _dbContext;
    private readonly IMediator _mediator;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILeadsRepository _leadsRepository;
    private readonly IEventPublisher _eventPublisher;

    public LeadsInterceptor(
        ICampaignEventsLookupRepository campaignEventsLookupRepository,
        ICreatioBus creatioBus,
        IDbContext dbContext,
        IMediator mediator,
        ISysSettingsService sysSettingsService,
        ILeadsRepository leadsRepository,
        IEventPublisher eventPublisher)
    {
        _campaignEventsLookupRepository = campaignEventsLookupRepository;
        _creatioBus = creatioBus;
        _dbContext = dbContext;
        _mediator = mediator;
        _sysSettingsService = sysSettingsService;
        _leadsRepository = leadsRepository;
        _eventPublisher = eventPublisher;
    }

    public override async ValueTask BeforeInsertAsync(Lead entity)
    {
        await SetCampaignAsync(entity);
        entity.RecordInactive = entity.BtcIsArchival;
    }

    public override async ValueTask BeforeUpdateAsync(Lead entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        await SetCorporateClientAsync(entity, changedProperties);
        await SetContactRelatedFieldsAsync(entity, changedProperties);
        await SetLeadMainProductIdAsync(entity, changedProperties);
        await SetProductVersionIdAsync(entity, changedProperties);
        await SetJobIdFromId3Async(entity, changedProperties);
        await SetMarketingEventIdAsync(entity, changedProperties);

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcIsArchival)))
        {
            entity.RecordInactive = entity.BtcIsArchival;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcLeadCampaignId)))
        {
            await SetCampaignAsync(entity);
        }
    }

    public override async ValueTask AfterInsertAsync(Lead entity)
    {
        await CreateCampaignNewLeadActivityAsync(entity);
        await SetContactNoteAsync(entity);
        await SubscribeContactByLeadProductAsync(entity);
        await SetNameAsync(entity);
    }

    public override async ValueTask AfterUpdateAsync(Lead entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name.In(
            nameof(Lead.LeadTypeId),
            nameof(Lead.QualifiedContactId),
            nameof(Lead.QualifiedAccountId),
            nameof(Lead.Contact),
            nameof(Lead.Account))))
        {
            await SetNameAsync(entity);
        }

        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualifyStatusId)) &&
            (entity.QualifyStatusId == DbConst.Leads.QualifyStatuses.Disqualified || (
                entity.QualifyStatusId == DbConst.Leads.QualifyStatuses.QualificationNotPassed &&
                entity.LeadTypeId == DbConst.Leads.Types.NewSales)))
        {
            await _creatioBus.Publish(new CloseDisqualifiedLeadActivities(entity.Id));
        }

        if (changedProperties.Any(x => x.Property.Name.In(nameof(Lead.QualifyStatusId), nameof(Lead.BtcLeadCampaignId))))
        {
            await CreateCampaignNewLeadActivityAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcContactNote)))
        {
            await SetContactNoteAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualifiedContactId)))
        {
            await SubscribeContactByLeadProductAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualificationPassed)) &&
            entity.QualificationPassed)
        {
            await _eventPublisher.LeadQualified(entity);
        }
    }

    private async Task SubscribeContactByLeadProductAsync(Lead entity)
    {
        var isMarketingEventIsSubscribed = entity.BtcMarketingEventId is not null &&
            ((await _campaignEventsLookupRepository.GetByIdAsync(entity.BtcMarketingEventId.Value))
            ?.IsSubscribedToEmailNewsletter ?? default);

        if (!isMarketingEventIsSubscribed ||
            entity.BtcLeadMainProductId is null ||
            entity.QualifiedContactId is null)
        {
            return;
        }

        await _mediator.Send(new SubscribeContactByLeadCommand(
            entity.QualifiedContactId!.Value,
            entity.BtcLeadMainProductId.Value));
    }

    private async Task SetJobIdFromId3Async(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcJobId3)))
        {
            if (string.IsNullOrWhiteSpace(lead.BtcJobId3))
            {
                lead.JobId = null;
                return;
            }

            var jobId = await _dbContext.Jobs
                .Where(x => x.BtcJobId3 == lead.BtcJobId3)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
            lead.JobId = jobId;
        }
    }

    private async Task SetContactNoteAsync(Lead entity)
    {
        if (entity.QualifiedContactId is not null)
        {
            await _creatioBus.Publish(new SetContactNoteCommand(
                entity.QualifiedContactId.Value,
                entity.BtcContactNote));
        }
    }

    private async Task SetCampaignAsync(Lead entity)
    {
        if (entity.BtcLeadCampaignId is null)
        {
            entity.ClearCampaign();
            return;
        }

        var campaign = await _dbContext.McferCampaigns
            .Where(x => x.Id == entity.BtcLeadCampaignId)
            .Select(x => new BtcMcferCampaign
            {
                BtcCampaniaTypeId = x.BtcCampaniaTypeId,
                BtcCampaniaType2Id = x.BtcCampaniaType2Id
            })
            .FirstOrDefaultAsync();
        entity.SetCampaign(campaign);
    }

    private async Task SetLeadMainProductIdAsync(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (lead.LeadTypeId == DbConst.Leads.Types.SubscriptionRenewal &&
            changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcMainProductCode)))
        {
            if (string.IsNullOrWhiteSpace(lead.BtcMainProductCode))
            {
                lead.BtcLeadMainProductId = null;
                lead.BtcLeadMainProductTypeId = null;
                return;
            }

            var product = await _dbContext.Products
                .Where(x => x.Code == lead.BtcMainProductCode &&
                            x.CategoryId == DbConst.Products.Categories.MainProduct)
                .Select(x => new
                {
                    x.Id,
                    x.BtcMainProductTypeId
                })
                .FirstOrDefaultAsync();

            if (product is null)
            {
                lead.Disqualify(DbConst.Leads.DisqualifyReasons.MainProductNotExists);
            }

            lead.BtcLeadMainProductId = product?.Id;
            lead.BtcLeadMainProductTypeId = product?.BtcMainProductTypeId;
        }
    }

    private async Task SetProductVersionIdAsync(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcProductVersionCode)))
        {
            if (string.IsNullOrWhiteSpace(lead.BtcProductVersionCode))
            {
                lead.BtcProductVersionId = null;
                return;
            }

            var versionId = await _dbContext.Products
                .Where(x => x.Code == lead.BtcProductVersionCode)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
            lead.BtcProductVersionId = versionId != Guid.Empty ? versionId : null;
        }
    }

    private async Task SetMarketingEventIdAsync(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.BtcCampaniaEventId)))
        {
            if (string.IsNullOrWhiteSpace(lead.BtcCampaniaEventId))
            {
                lead.BtcMarketingEventId = null;
                return;
            }

            var eventId = await _dbContext.BtcCampaniaEventLooks
                .Where(x => x.BtcCampaniaEventId == lead.BtcCampaniaEventId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
            lead.BtcMarketingEventId = eventId != Guid.Empty ? eventId : null;
        }
    }

    private async Task SetContactRelatedFieldsAsync(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualifiedContactId))
            && lead.QualifiedContactId is not null && lead.BtcBitrixId != default)
        {
            var contact = await _dbContext.Contacts
                .AsNoTracking()
                .Include(x => x.Account)
                .FirstOrDefaultAsync(x => x.Id == lead.QualifiedContactId);

            if (contact is not null)
            {
                lead.EnrichWithContact(contact);
                lead.EnrichWithAccount(contact.Account);

                if (contact.TypeId == DbConst.Contacts.Types.Employee)
                {
                    lead.Disqualify(DbConst.Leads.DisqualifyReasons.EmployeeContact);
                }
            }
        }
    }

    private async Task SetCorporateClientAsync(Lead lead, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualifiedContactId)) &&
            lead.QualifiedContactId is not null)
        {
            lead.BtcCorporateClient = await _dbContext.Contacts
                .Where(x => x.Id == lead.QualifiedContactId)
                .Select(x => x.BtcCorporateClient)
                .FirstOrDefaultAsync();
        }
        else if (changedProperties.Any(x => x.Property.Name == nameof(Lead.QualifiedAccountId)) &&
            lead.QualifiedAccountId is not null)
        {
            lead.BtcCorporateClient = await _dbContext.Accounts
                .Where(x => x.Id == lead.QualifiedAccountId)
                .Select(x => x.BtcCorporateClient)
                .FirstOrDefaultAsync();
        }
    }

    private async Task CreateCampaignNewLeadActivityAsync(Lead entity)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.BtcUseOldWorkWithLeadLogic))
        {
            return;
        }

        if (entity.QualifyStatusId == DbConst.Leads.QualifyStatuses.New &&
            !entity.LeadTypeId.In(DbConst.Leads.Types.SubscriptionRenewal, DbConst.Leads.Types.Receivables) &&
            entity.BtcLeadCampaignId is not null)
        {
            await _creatioBus.Publish(new CreateCampaignNewLeadActivity(entity.Id));
        }
    }

    private async Task SetNameAsync(Lead lead)
    {
        if (lead.InformationSourceId == DbConst.Leads.InformationSources.IncomingCall)
        {
            return;
        }

        await UpdateLeadNameAsync(lead.Id);
    }

    private async Task UpdateLeadNameAsync(Guid leadId)
    {
        if (_sysSettingsService.GetValue<bool>(SysSettingsConst.FillingInLeadNameWithProcess))
        {
            return;
        }

        await _leadsRepository.UpdateLeadNameAsync(leadId);
    }
}
