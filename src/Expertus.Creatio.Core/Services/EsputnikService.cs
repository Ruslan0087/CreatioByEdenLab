using AutoMapper;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.Extensions;
using Expertus.Creatio.Abstractions.Clients.Esputnik;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Core.Features.EmailCampaigns.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Esputnik;
using Expertus.Creatio.Data.Integrations.Esputnik.Clients;
using Expertus.Creatio.Data.Integrations.Esputnik.ContactActivities;
using Expertus.Creatio.Data.Integrations.Esputnik.Emails;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Microsoft.FeatureManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Terrasoft.Core.Entities;

namespace Expertus.Creatio.Core.Services;

public class EsputnikService : IEsputnikService
{
    private const int MaxContactActivities = 1000;
    private const int BulkRequestContactCount = 3000;
    private readonly IDbContext _dbContext;
    private readonly IUserContext _userContext;
    private readonly IEsputnikClient _esputnikClient;
    private readonly IFeatureManager _featureManager;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IHashingService _hashingService;
    private readonly ILiveUpdatesService _liveUpdatesService;
    private readonly ILogger<EsputnikService> _logger;
    private readonly IDistributedCache _distributedCache;
    private readonly IDistributedLock _distributedLock;
    private readonly IMediator _mediator;
    private readonly IMapper _mapper;
    private readonly IDateTimeService _dateTimeService;

    public EsputnikService(
        IDbContext dbContext,
        IUserContext userContext,
        IEsputnikClient esputnikClient,
        IFeatureManager featureManager,
        ISysSettingsService sysSettingsService,
        IHashingService hashingService,
        ILiveUpdatesService liveUpdatesService,
        ILogger<EsputnikService> logger,
        IDistributedCache distributedCache,
        IDistributedLock distributedLock,
        IMediator mediator,
        IMapper mapper,
        IDateTimeService dateTimeService)
    {
        _dbContext = dbContext;
        _userContext = userContext;
        _esputnikClient = esputnikClient;
        _featureManager = featureManager;
        _sysSettingsService = sysSettingsService;
        _hashingService = hashingService;
        _liveUpdatesService = liveUpdatesService;
        _logger = logger;
        _distributedCache = distributedCache;
        _distributedLock = distributedLock;
        _mediator = mediator;
        _mapper = mapper;
        _dateTimeService = dateTimeService;
    }

    public async Task AddUpdateContactAsync(Guid contactId, Guid? directionId = default, CancellationToken cancellationToken = default)
    {
        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikIntegration))
        {
            _logger.LogWarning("EnableEsputnikIntegration feature is disable. Contact {@ContactId} sync skipped", contactId);
            return;
        }

        var accounts = await _dbContext.EsputnikAccountDirections
            .Where(x => x.DirectionInContacts.Any(y => y.DirectionId == x.DirectionId && y.ContactId == contactId))
            .ToListAsync(cancellationToken);

        var accountIds = directionId is not null
            ? accounts.Where(x => x.DirectionId == directionId).Select(x => x.EsputnikAccountId).Distinct()
            : accounts.Select(x => x.EsputnikAccountId).Distinct();

        await Task.WhenAll(accountIds.Select(accountId => CallAddUpdateContactAsync(accountId!.Value)));
        return;

        async Task CallAddUpdateContactAsync(Guid accountId)
        {
            var (contact, fields) = await GetContactWithCustomFieldsAsync(accountId, contactId);
            var request = new EsputnikAddUpdateClientRequest
            {
                FirstName = contact.GetTypedColumnValue<string>(nameof(Contact.GivenName)),
                LastName = contact.GetTypedColumnValue<string>(nameof(Contact.Surname)),
                ExternalCustomerId = contact.PrimaryColumnValue.ToString(),
                Channels = new List<EsputnikAddUpdateClientChannelRequest>
                {
                    new("email", contact.GetTypedColumnValue<string>(nameof(Contact.Email))),
                    new("sms", contact.GetTypedColumnValue<string>(nameof(Contact.MobilePhone)))
                },
                Fields = fields
            };
            _logger.LogInformation(
                "Synchronizing {@ContactId} client with Esputnik {@AccountId} account {@Request}", contactId, accountId, request);

            var @lock = $"EsputnikUpdateContactLock:{accountId}:{contactId}";
            var lockKey = $"EsputnikUpdateContactRequest:{accountId}:{contactId}";
            await using (await _distributedLock.AcquireLock(@lock, cancellationToken: cancellationToken))
            {
                var cacheValue =
                    await _distributedCache.GetAsync<EsputnikAddUpdateClientRequest>(lockKey, cancellationToken: cancellationToken);
                if (cacheValue == default || cacheValue.ToString() != request.ToString())
                {
                    await _esputnikClient.AddUpdateClientAsync(accountId, request, cancellationToken);
                    var options = new DistributedCacheEntryOptions
                    {
                        AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(60)
                    };
                    await _distributedCache.SetAsync(lockKey, request, cacheOptions: options, cancellationToken: cancellationToken);
                }
                else
                {
                    _logger.LogWarning(
                        "Duplicated request, synchronizing {@ContactId} client with Esputnik {@AccountId} was skipped", contactId, accountId);
                }
            }
        }
    }

    public async Task AddUpdateContactsBulkAsync(CancellationToken cancellationToken = default)
    {
        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikIntegration))
        {
            _logger.LogWarning(
                "EnableEsputnikIntegration feature is disable. Contacts synchronization was skipped");
            return;
        }

        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikContactsBulkSynchronization))
        {
            _logger.LogWarning(
                "EnableEsputnikContactsBulkSynchronization feature is disable. Contacts synchronization was skipped");
            return;
        }

        var accountIds = await _dbContext.EsputnikAccountDirections
            .AsNoTracking()
            .Where(x => x.DirectionInContacts.Any(y => y.DirectionId == x.DirectionId && (y.IsSubscribedToEmailNewsletter && y.Contact!.BtcEmailVerified)))
            .Select(x => x.EsputnikAccountId)
            .ToListAsync(cancellationToken);

        foreach (var accountId in accountIds.Distinct())
        {
            await CallBulkAddUpdateContactsByAccountAsync(accountId!.Value);
        }

        return;

        async Task CallBulkAddUpdateContactsByAccountAsync(Guid accountId)
        {
            _logger.LogWarning("Esputnik {@AccountId} account synchronization started", accountId);

            var fields = await _dbContext.EsputnikCustomFields
                .AsNoTracking()
                .Where(x => x.EsputnikAccountId == accountId)
                .ToListAsync(cancellationToken: cancellationToken);

            var request = new EsputnikAddUpdateClientsBulkRequest
            {
                CustomFieldsIds = fields.Count == 0 ? [] : fields.Select(x => x.EsputnikFieldId).ToList()
            };

            var offset = 0;

            do
            {
                request.Contacts = new List<EsputnikAddUpdateClientRequest>();
                var endEsputnikAccountSync = true;
                var contacts = await GetContactsWithCustomFieldsAsync(accountId, fields, offset);
                foreach (var contact in contacts)
                {
                    if (endEsputnikAccountSync)
                    {
                        endEsputnikAccountSync = false;
                    }

                    request.Contacts.Add(new EsputnikAddUpdateClientRequest
                    {
                        FirstName = contact.GetTypedColumnValue<string>(nameof(Contact.GivenName)),
                        LastName = contact.GetTypedColumnValue<string>(nameof(Contact.Surname)),
                        ExternalCustomerId = contact.GetColumnValue(nameof(EdlDirectionInContact.ContactId)).ToString(),
                        Channels = new List<EsputnikAddUpdateClientChannelRequest>
                        {
                            new("email", contact.GetTypedColumnValue<string>(nameof(Contact.Email))),
                            new("sms", contact.GetTypedColumnValue<string>(nameof(Contact.MobilePhone)))
                        },
                        Fields = fields.Select(x =>
                            new EsputnikAddUpdateClientFieldsRequest(
                                x.EsputnikFieldId,
                                x.IsVirtual
                                    ? GetVirtualFieldValue(contact, x.ColumnPath)
                                    : contact.GetColumnValue(x.ColumnPath).ToString()))
                            .ToList()
                    });
                }

                if (endEsputnikAccountSync)
                {
                    break;
                }

                _logger.LogWarning(
                    "Esputnik {@AccountId} account sync in progress with {ContactsCount} contacts at offset {Offset}",
                    accountId,
                    request.Contacts.Count,
                    offset);
                await _esputnikClient.AddUpdateClientsBulkAsync(accountId, request, cancellationToken);

                offset += BulkRequestContactCount;
            } while (true);

            _logger.LogWarning("Esputnik {@AccountId} account synchronization ended", accountId);
        }

        async Task<IEnumerable<Entity>> GetContactsWithCustomFieldsAsync(
            Guid accountId,
            IEnumerable<EdlEsputnikCustomField> fields,
            int offset)
        {
            var esq = new EntitySchemaQuery(_userContext.Connection.EntitySchemaManager, nameof(EdlDirectionInContact))
            {
                UseAdminRights = false
            };
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.Id)}").Name = nameof(EdlDirectionInContact.ContactId);
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.GivenName)}").Name = nameof(Contact.GivenName);
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.Surname)}").Name = nameof(Contact.Surname);
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.Email)}").Name = nameof(Contact.Email);
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.MobilePhone)}").Name = nameof(Contact.MobilePhone);
            esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{nameof(Contact.BtcBitrixId)}").Name = nameof(Contact.BtcBitrixId);
            foreach (var field in fields.Where(x => !x.IsVirtual && esq.Columns.FindByName(x.ColumnPath) is null))
            {
                esq.AddColumn($"{nameof(EdlDirectionInContact.Contact)}.{field.ColumnPath}").Name = field.ColumnPath;
            }

            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "IsSubscribedToEmailNewsletter", true));
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "Contact.BtcEmailVerified", true));
            esq.Filters.Add(esq.CreateFilterWithParameters(FilterComparisonType.Equal, "[EdlEsputnikAccountDirection:Direction:Direction].EsputnikAccount", accountId));

            var contacts = await esq.GetEntityCollectionAsync(_userContext.Connection, BulkRequestContactCount, offset);
            return contacts.GroupBy(x => x.GetColumnValue(nameof(EdlDirectionInContact.ContactId))).Select(x => x.First());
        }
    }

    public async Task RemoveUnsubscribeEmailAsync(Guid contactDirectionId, CancellationToken cancellationToken = default)
    {
        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikIntegration))
        {
            _logger.LogWarning("EnableEsputnikIntegration feature is disable. Email campaign skipped");
            return;
        }

        var contactDirection = await _dbContext.ContactDirections
            .Include(x => x.Contact)
            .FindAsync(contactDirectionId, cancellationToken);

        var accountId = await _dbContext.EsputnikAccountDirections
            .Where(x => x.DirectionId == contactDirection!.DirectionId)
            .Select(x => x.EsputnikAccountId)
            .FirstOrDefaultAsync(cancellationToken);
        if (accountId is null)
        {
            _logger.LogWarning("AccountId not found by {@Direction} for removal of email unsubscribe", contactDirection!.DirectionId);
            return;
        }

        _logger.LogInformation(
            "Removing email unsubscribe for {@Email} and {@Direction}",
            contactDirection!.Contact!.Email,
            contactDirection.DirectionId);

        try
        {
            await _esputnikClient.RemoveEmailUnsubscribeAsync(accountId.Value, contactDirection.Contact!.Email, cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Errors occurred in remove unsubscribe email");
            contactDirection.IsSubscribedToEmailNewsletter = false;
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<EsputnikTemplatedEmailResult> SendTemplatedEmailsAsync(EsputnikTemplatedEmail email, CancellationToken cancellationToken = default)
    {
        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikIntegration))
        {
            _logger.LogWarning("EnableEsputnikIntegration feature is disable. Email campaign skipped");
            return new EsputnikTemplatedEmailResult(EsputnikTemplatedEmailStatus.Failed);
        }

        var request = new EsputnikSendPreparedEmailsRequest
        {
            IsEmail = true,
            Recipients = email.Audience.Select(x => new EsputnikSendPreparedEmailsRecipientRequest
            {
                ExternalRequestId = x.AudienceId.ToString(),
                ExternalCustomerId = x.ContactId.ToString(),
                Locator = x.Email
            })
        };
        _logger.LogInformation("Sending Esputnik emails {@Request}", request);

        try
        {
            var response = await _esputnikClient.SendPreparedMessageAsync(
                email.Account.Id,
                email.TemplateId,
                request,
                cancellationToken);
            var responseAudience = response.Results
                .Join(email.Audience, r => r.Locator, c => c.Email, (r, c) => c with { Status = r.Status });

            return new EsputnikTemplatedEmailResult(
                EsputnikTemplatedEmailStatus.OK, responseAudience);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Email campaign sending failed with {@Request}", request);
            return new EsputnikTemplatedEmailResult(EsputnikTemplatedEmailStatus.Failed);
        }
    }

    public async Task UpdateEmailCampaignNameAsync(Guid emailCampaignId, CancellationToken cancellationToken = default)
    {
        if (!await _featureManager.IsEnabledAsync(Data.Features.EnableEsputnikIntegration))
        {
            _logger.LogWarning("EnableEsputnikIntegration feature is disable. Email campaign skipped");
            return;
        }

        var emailCampaign = await _dbContext.EmailCampaigns
            .FirstOrDefaultAsync(x => x.Id == emailCampaignId, cancellationToken);
        if (emailCampaign?.EsputnikAccountId is null || string.IsNullOrEmpty(emailCampaign.EsputnikTemplate))
        {
            _logger.LogWarning("Unable to fetch Esputnik Template name for {@Campaign}", emailCampaignId);
            return;
        }

        var response = await _esputnikClient.GetEmailTemplateAsync(
            emailCampaign.EsputnikAccountId.Value,
            emailCampaign.EsputnikTemplate!,
            cancellationToken);
        if (string.IsNullOrEmpty(response.Name))
        {
            emailCampaign.StatusId = DbConst.EmailCampaigns.Statuses.Draft;
            await _liveUpdatesService.Send(
                "SetEmailCampaignErrorVisible",
                new { IsVisible = true },
                cancellationToken);
        }
        else
        {
            emailCampaign.Name = response.Name;
            await _liveUpdatesService.Send("SetEmailCampaignErrorVisible", new
            {
                IsVisible = false
            });
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task ProcessContactActivitiesAsync(DateTime dateFrom = default, CancellationToken cancellationToken = default)
    {
        // TODO Remove Where after added supporting SoftDelete for ToListAsync
        var esputnikAccounts = await _dbContext.EsputnikAccounts
            .Where(x => !x.RecordInactive)
            .Select(x => x.Id)
            .ToListAsync(cancellationToken: cancellationToken);
        var dateTo = _dateTimeService.UtcNow.AddMinutes(-1);
        if (dateFrom == default)
        {
            dateFrom = _dateTimeService.UtcNow.AddDays(-1);
        }

        var request = new EsputnikGetContactActivitiesRequest(dateFrom, dateTo)
        {
            MaxRows = MaxContactActivities
        };
        foreach (var esputnikAccountId in esputnikAccounts)
        {
            ICollection<EsputnikGetContactActivity> contactActivities;
            Guid? offsetId = null;
            do
            {
                request.LastContactActivityId = offsetId;
                contactActivities = await _esputnikClient.GetContactActivitiesAsync(esputnikAccountId, request, cancellationToken);
                try
                {
                    var emailActivities = contactActivities
                        .Where(x => x.MediaType == EsputnikConstants.MediaTypes.Email)
                        .ToList();
                    if (emailActivities.Count > 0)
                    {
                        await _mediator.Send(_mapper.Map<UpdateEmailCampaignAudienceCommand>(emailActivities), cancellationToken);
                    }

                    var unsubscribedActivities =
                        emailActivities.Where(x => x.Status == EsputnikConstants.ActivityStatuses.Unsubscribed);
                    if (unsubscribedActivities.Any())
                    {
                        await _mediator.Send(_mapper.Map<UnsubscribeContactDirectionCommand>(unsubscribedActivities), cancellationToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Process esputnik contact email activity failed with {@Activities} of {EsputnikAccountId}",
                        contactActivities,
                        esputnikAccountId);
                }
                finally
                {
                    offsetId = contactActivities.LastOrDefault()?.Id;
                }
            }
            while (contactActivities.Count != 0);
        }
    }

    private async Task<(Entity Contact, List<EsputnikAddUpdateClientFieldsRequest> CustomFields)> GetContactWithCustomFieldsAsync(Guid accountId, Guid contactId)
    {
        var fields = await _dbContext.EsputnikCustomFields.Where(x => x.EsputnikAccountId == accountId).ToListAsync();

        var contactEsq = new EntitySchemaQuery(_userContext.Connection.EntitySchemaManager, "Contact")
        {
            UseAdminRights = false,
            PrimaryQueryColumn = { IsAlwaysSelect = true }
        };
        contactEsq.AddColumn(nameof(Contact.GivenName));
        contactEsq.AddColumn(nameof(Contact.Surname));
        contactEsq.AddColumn(nameof(Contact.Email));
        contactEsq.AddColumn(nameof(Contact.MobilePhone));
        contactEsq.AddColumn(nameof(Contact.BtcBitrixId));
        var columnNames =
            (from field in fields
            where !field.IsVirtual
            let column = contactEsq.AddColumn(field.ColumnPath).Name
            select (field.EsputnikFieldId, Column: column)).ToList();
        var contact = contactEsq.GetEntity(_userContext.Connection, contactId);
        var customFields = columnNames.Select(c => new EsputnikAddUpdateClientFieldsRequest(
            c.EsputnikFieldId, contact.GetColumnValue(c.Column).ToString())).ToList();
        customFields.AddRange(GetVirtualFields(contact, fields));
        return (contact, customFields);
    }

    private IEnumerable<EsputnikAddUpdateClientFieldsRequest> GetVirtualFields(Entity contact, IEnumerable<EdlEsputnikCustomField> fields)
    {
        return fields.Where(x => x.IsVirtual).Select(field => new EsputnikAddUpdateClientFieldsRequest(
            field.EsputnikFieldId,
            GetVirtualFieldValue(contact, field.ColumnPath)));
    }

    private string GetVirtualFieldValue(Entity contact, string? columnName)
    {
        var sendId = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3SendId);
        var salt = _sysSettingsService.GetValue<string>(SysSettingsConst.Id3Salt);
        var userId = contact.GetTypedColumnValue<string>("BtcBitrixId");
        return columnName switch
        {
            "Hash" => _hashingService.ToMD5(string.Concat(sendId, userId, salt)),
            "SendId" => sendId,
            _ => string.Empty
        };
    }
}
