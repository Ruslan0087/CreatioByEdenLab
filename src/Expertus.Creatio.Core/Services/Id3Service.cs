using AutoMapper;
using Edenlab.Creatio;
using Edenlab.Creatio.Abstractions;
using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EventSourcing;
using Expertus.Creatio.Abstractions.Clients.Id3;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Core.Events.Leads;
using Expertus.Creatio.Core.Features.Id3;
using Expertus.Creatio.Core.Features.Id3.Leads.Models;
using Expertus.Creatio.Core.Projection;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Expertus.Creatio.Data.Integrations.Id3.Accounts;
using Expertus.Creatio.Data.Integrations.Id3.Jobs;
using Expertus.Creatio.Data.Integrations.Id3.Licenses;
using Expertus.Creatio.Data.Integrations.Id3.Profiles;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using Expertus.Creatio.Data.Jobs;
using FluentValidation;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Contact = Expertus.Creatio.Data.Entities.Contact;

namespace Expertus.Creatio.Core.Services;

public class Id3Service : IId3Service
{
    private readonly IDbContext _dbContext;
    private readonly IId3Client _id3Client;
    private readonly IEventStore _eventStore;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly ILogger<Id3Service> _logger;
    private readonly IDateTimeService _dateTimeService;
    private readonly IMapper _mapper;
    private readonly IDistributedCache _distributedCache;
    private readonly IDistributedLock _distributedLock;
    private readonly IValidator<Id3UpdateUserCareerRequest> _userCareerRequestValidator;

    public Id3Service(
        IDbContext dbContext,
        IId3Client id3Client,
        IEventStore eventStore,
        ILocalizationStorage localizationStorage,
        ISysSettingsService sysSettingsService,
        ILogger<Id3Service> logger,
        IDateTimeService dateTimeService,
        IMapper mapper,
        IDistributedCache distributedCache,
        IDistributedLock distributedLock,
        IValidator<Id3UpdateUserCareerRequest> userCareerRequestValidator)
    {
        _dbContext = dbContext;
        _id3Client = id3Client;
        _eventStore = eventStore;
        _localizationStorage = localizationStorage;
        _sysSettingsService = sysSettingsService;
        _logger = logger;
        _dateTimeService = dateTimeService;
        _mapper = mapper;
        _distributedCache = distributedCache;
        _distributedLock = distributedLock;
        _userCareerRequestValidator = userCareerRequestValidator;
    }

    public async Task ChangeContactEmailAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var contact = await _dbContext.Contacts.FindAsync(contactId, cancellationToken);
        if (contact is null)
        {
            throw new EntityNotFoundException(nameof(Contact), contactId);
        }

        var request = new Id3ChangeUserEmailRequest
        {
            UserId = contact.BtcBitrixId!,
            Email = contact.Email,
            NewEmail = contact.BtcEmailVerification
        };
        _logger.LogInformation("Changing user email in Id3 {@Request}", request);

        try
        {
            var response = await _id3Client.ChangeUserEmailAsync(request, cancellationToken);

            if (response.Status == 2)
            {
                contact.BtcLinkChangeEmail = response.Link;

                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            else if (response.Status == 1)
            {
                throw new BusinessException(response.ErrorMessages!);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errors occurred during Id3 change user email request");
            throw;
        }
    }

    // TODO: Revert changes to transfer date/time values. We have to pass values in UTC.
    public async Task PutContactAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var contact = await _dbContext.Contacts.Select(x => new
        {
            x.Id,
            x.BtcBitrixId,
            x.Email,
            x.Surname,
            x.GivenName,
            x.MiddleName,
            x.BirthDate,
            x.MobilePhone,
            x.ModifiedOn,
            x.TypeId,
            AccountName = x.Account!.Name,
            JobName = x.Job!.Name,
            JobId3 = x.Job!.BtcJobId3
        }).FirstOrDefaultAsync(x => x.Id == contactId, cancellationToken: cancellationToken);

        if (contact is null)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.contact_not_found"));
        }

        if (contact.TypeId == DbConst.Contacts.Types.Employee)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.contact_employee"));
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
        var request = new Id3PutProfileRequest
        {
            UserId = contact.BtcBitrixId,
            Email = contact.Email,
            FirstName = contact.GivenName,
            MiddleName = contact.MiddleName,
            LastName = contact.Surname,
            Phone = contact.MobilePhone,
            Company = contact.AccountName,
            Birthday = contact.BirthDate is null
                ? string.Empty
                : TimeZoneInfo.ConvertTimeFromUtc(contact.BirthDate.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            UpdateDate = TimeZoneInfo.ConvertTimeFromUtc(contact.ModifiedOn!.Value, timeZone)
                .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            JobTitle = contact.JobName,
            JobCode = contact.JobId3,
            ContactId = contact.Id.ToString()
        };
        try
        {
            _logger.LogInformation("Sending put profile {@Request} to ID3", request);
            var response = await _id3Client.PutProfileAsync(request, cancellationToken);
            if (response.Status == 1)
            {
                throw new BusinessException(response.ErrorMessages!);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errors occurred during Id3 add profile request");
            throw;
        }
    }

    // TODO: Revert changes to transfer date/time values. We have to pass values in UTC.
    public async Task UpdateContactAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var contact = await _dbContext.Contacts.Select(x => new
        {
            x.Id,
            x.BtcBitrixId,
            x.Surname,
            x.GivenName,
            x.MiddleName,
            x.BirthDate,
            x.MobilePhone,
            x.ModifiedOn,
            x.TypeId,
            AccountName = x.Account!.Name,
            JobName = x.Job!.Name,
            JobId3 = x.Job!.BtcJobId3
        }).FirstOrDefaultAsync(x => x.Id == contactId, cancellationToken: cancellationToken);

        if (contact is null)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.contact_not_found"));
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
        var request = new Id3UpdateProfileRequest
        {
            UserId = contact.BtcBitrixId,
            FirstName = contact.GivenName,
            MiddleName = contact.MiddleName,
            LastName = contact.Surname,
            Phone = contact.MobilePhone,
            Company = contact.AccountName,
            Birthday = contact.BirthDate is null
                ? string.Empty
                : TimeZoneInfo.ConvertTimeFromUtc(contact.BirthDate.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            UpdateDate = TimeZoneInfo.ConvertTimeFromUtc(contact.ModifiedOn!.Value, timeZone)
                .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            JobTitle = contact.JobName,
            JobCode = contact.JobId3,
            ContactId = contact.Id.ToString()
        };
        try
        {
            _logger.LogInformation("Sending update profile {@Request} to ID3", request);
            var response = await _id3Client.UpdateProfileAsync(request, cancellationToken);
            if (response.Status == 1)
            {
                throw new BusinessException(response.ErrorMessages!);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errors occurred during Id3 update profile request");
            throw;
        }
    }

    public async Task CreateLeadsAsync(Guid batchId, CancellationToken cancellationToken)
    {
        var id3Leads = await _eventStore.ReadAsync<Id3LeadBatch>(batchId, "id3-leads", cancellationToken);
        id3Leads.BatchId = batchId;

        if (id3Leads.IsCompleted || id3Leads.Leads.Count == 0)
        {
            _logger.LogWarning("Lead batch processing skipped. Batch {BatchId} is already Completed or has no items", batchId);
            return;
        }

        await InternalCreateLeadsAsync(id3Leads, cancellationToken);

        await _eventStore.WriteAsync(batchId, new Id3LeadBatchCompleted(), "id3-leads", cancellationToken);
    }

    public async Task CreateExcelLeadsAsync(CancellationToken cancellationToken)
    {
        var leadsToImport = await _dbContext.LeadImports
            .Skip(0)
            .Take(2000)
            .Where(x => !x.IsImportCompleted)
            .ToListAsync(cancellationToken: cancellationToken);

        if (leadsToImport.Count == 0)
        {
            _logger.LogWarning("Lead import processing skipped. There are no leads to import");
            return;
        }

        var batch = new Id3LeadBatch();
        foreach (var leadToImport in leadsToImport)
        {
            batch.ApplyEvent(_mapper.Map<Id3LeadReceived>(leadToImport));
            leadToImport.Complete();
        }

        await InternalCreateLeadsAsync(batch, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateSendIdAsync(CancellationToken cancellationToken)
    {
        var response = await _id3Client.GetSendIdAsync(cancellationToken);

        _sysSettingsService.SetValue(SysSettingsConst.Id3SendId, response.Code);
    }

    public async Task UpdateContactDirectionsAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var userId = await _dbContext.Contacts
            .Where(x => x.Id == contactId)
            .Select(x => x.BtcBitrixId)
            .FirstOrDefaultAsync(cancellationToken);
        if (string.IsNullOrEmpty(userId))
        {
            throw new EntityNotFoundException(nameof(Contact), contactId);
        }

        var request = await _dbContext.ContactDirections
            .Where(x => x.ContactId == contactId &&
                x.SubscriptionStatusSourceId != DbConst.SubscriptionStatusSources.Id3)
            .Select(x => new Id3UpdateUserDirectionRequest
            {
                DirectionId = x.DirectionId,
                IsSubscribedToEmailNewsletter = x.IsSubscribedToEmailNewsletter
            }).ToListAsync(cancellationToken);
        if (request.Count == 0)
        {
            return;
        }

        await _id3Client.UpdateProfileDirectionsAsync(userId!, request, cancellationToken);
    }

    public async Task BatchUpdateContactDirectionsAsync(int? daysToProcess, CancellationToken cancellationToken = default)
    {
        var skip = 0;
        const int recordsCount = 500;
        IList<Contact> contacts;
        do
        {
            contacts = await FetchContactWithDirectionsAsync(skip, recordsCount, daysToProcess ?? 1, cancellationToken);
            foreach (var contact in contacts)
            {
                try
                {
                    await UpdateContactDirectionsAsync(contact.Id, cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Errors occured while sending directions to Id3");
                }
            }

            skip += recordsCount;
        }
        while (contacts.Count > 0);
    }

    private async Task<IList<Contact>> FetchContactWithDirectionsAsync(int skip, int take, int daysToProcess, CancellationToken ct)
    {
        var createdOn = _dateTimeService.UtcNow.AddDays(-daysToProcess);
        return await _dbContext.Contacts
            .AsNoTracking()
            .Skip(skip)
            .Take(take)
            .OrderBy(x => x.Id)
            .Where(x => x.ContactDirections.Any(y => y.ContactId == x.Id &&
                (y.CreatedOn >= createdOn && y.CreatedOn <= _dateTimeService.UtcNow)))
            .ToListAsync(ct);
    }

    private async Task InternalCreateLeadsAsync(Id3LeadBatch id3Leads, CancellationToken cancellationToken)
    {
        var context = new CreateId3LeadsContext();

        await Task.WhenAll(FetchJobs(), FetchProducts(), FetchEvents(), FetchContacts());

        var eventIds = id3Leads.Leads.Select(lead => lead.EventId).ToList();

        var existingIds = await _dbContext.Leads
            .Where(entity => eventIds.Contains(entity.Id))
            .Select(entity => entity.Id)
            .ToListAsync(cancellationToken);

        _logger.LogInformation("Id3 Lead batch {BatchId} started saving...", id3Leads.BatchId);

        foreach (var id3Lead in id3Leads.Leads.Where(lead => eventIds.Except(existingIds).Contains(lead.EventId)).ToList())
        {
            var newLead = id3Lead.CreateLead();
            if (id3Lead.EventId == Guid.Empty)
            {
                newLead.Id = Guid.NewGuid();
            }

            newLead.JobId = context.Jobs?.Find(x => x.BtcJobId3 == id3Lead.BtcJobId3)?.Id;
            newLead.BtcProductVersionId = context.Products?.Find(x => x.Code == id3Lead.BtcProductVersionCode)?.Id;
            if (string.IsNullOrWhiteSpace(id3Lead.BtcMainProductCode))
            {
                newLead.Disqualify(DbConst.Leads.DisqualifyReasons.MissingMainProduct);
            }

            var mainProduct = context.Products?.Find(x =>
                x.Code == id3Lead.BtcMainProductCode &&
                x.CategoryId == DbConst.Products.Categories.MainProduct);
            if (mainProduct is null)
            {
                newLead.Disqualify(DbConst.Leads.DisqualifyReasons.MainProductNotExists);
            }

            newLead.BtcLeadMainProductId = mainProduct?.Id;
            newLead.BtcLeadMainProductTypeId = mainProduct?.BtcMainProductTypeId;
            newLead.BtcMarketingEventId = context.Events?.Find(x => x.BtcCampaniaEventId == id3Lead.BtcCampaniaEventId)?.Id;

            var contact = context.Contacts?.Find(x => x.BtcBitrixId == id3Lead.BtcBitrixId);
            if (contact is not null)
            {
                newLead.EnrichWithContact(contact);
                if (contact.TypeId == DbConst.Contacts.Types.Employee)
                {
                    newLead.Disqualify(DbConst.Leads.DisqualifyReasons.EmployeeContact);
                }
            }
            else
            {
                newLead.Disqualify(DbConst.Leads.DisqualifyReasons.ContactNotExists);
            }

            newLead.EnrichWithAccount(contact?.Account);

            _dbContext.Leads.Add(newLead);
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Id3 Lead batch {@BatchId} saved", id3Leads.BatchId);
        return;

        async Task FetchJobs()
        {
            var id3Jobs = id3Leads.Leads.Where(x => !string.IsNullOrEmpty(x.BtcJobId3)).Select(x => x.BtcJobId3).ToList();
            context.Jobs = id3Jobs.Count > 0
                ? await _dbContext.Jobs.AsNoTracking()
                    .Where(x => id3Jobs.Contains(x.BtcJobId3))
                    .ToListAsync(cancellationToken)
                : new List<Job>();
        }

        async Task FetchProducts()
        {
            var productVersionCodes = id3Leads.Leads.Where(x => !string.IsNullOrEmpty(x.BtcProductVersionCode))
                .Select(x => x.BtcProductVersionCode);
            var mainProductCodes = id3Leads.Leads.Where(x => !string.IsNullOrEmpty(x.BtcMainProductCode))
                .Select(x => x.BtcMainProductCode);

            var id3Products = productVersionCodes.Union(mainProductCodes).Distinct().ToList();
            context.Products = id3Products.Count > 0
                ? await _dbContext.Products.AsNoTracking()
                    .Where(x => id3Products.Contains(x.Code))
                    .ToListAsync(cancellationToken)
                : new List<Product>();
        }

        async Task FetchEvents()
        {
            var id3Events = id3Leads.Leads.Where(x => !string.IsNullOrEmpty(x.BtcCampaniaEventId)).Select(x => x.BtcCampaniaEventId).ToList();
            context.Events = id3Events.Count > 0
                ? await _dbContext.BtcCampaniaEventLooks.AsNoTracking()
                    .Where(x => id3Events.Contains(x.BtcCampaniaEventId))
                    .ToListAsync(cancellationToken)
                : new List<BtcCampaniaEventLook>();
        }

        async Task FetchContacts()
        {
            var id3Contacts = id3Leads.Leads.Where(x => !string.IsNullOrEmpty(x.BtcBitrixId)).Select(x => x.BtcBitrixId).ToList();
            context.Contacts = id3Contacts.Count > 0
                ? await _dbContext.Contacts
                    .Include(x => x.Account)
                    .Where(x => id3Contacts.Contains(x.BtcBitrixId))
                    .ToListAsync(cancellationToken)
                : new List<Contact>();
        }
    }

    public async Task UpdateJobAsync(UpdateJobDto jobDto, CancellationToken cancellationToken)
    {
        var request = new Id3UpdateJobRequest
        {
            Id = jobDto.Id,
            Name = jobDto.Name,
            MacroJobId = jobDto.MacroJobId,
            Inactive = jobDto.Inactive,
            JobCode = jobDto.Id3Code
        };

        await _id3Client.UpdateJobAsync(request, cancellationToken);
    }

    public async Task UpdateUserCareerAsync(Guid contactCareerId, CancellationToken cancellationToken)
    {
        try
        {
            var contactCareer = await _dbContext.ContactCareers
                .Select(x => new
                {
                    x.Id,
                    x.Primary,
                    UserId = x.Contact!.BtcBitrixId,
                    AccountName = x.Account!.Name,
                    AccountEdrpou = x.Account!.BtcEDRPOU1
                })
                .FirstOrDefaultAsync(x => x.Id == contactCareerId, cancellationToken);
            if (contactCareer is null)
            {
                throw new EntityNotFoundException(nameof(ContactCareer), contactCareerId);
            }

            var request = new Id3UpdateUserCareerRequest
            {
                Edpou = contactCareer.AccountEdrpou ?? string.Empty,
                Company = contactCareer.AccountName ?? string.Empty,
                IsActual = contactCareer.Primary
            };

            var validationResult = await _userCareerRequestValidator.ValidateAsync(request, cancellationToken);
            if (!validationResult.IsValid)
            {
                _logger.LogWarning("Unable to send user career to ID3 due to invalid state {@ValidationResult}", validationResult);
                return;
            }

            _logger.LogInformation("Sending update contact career {@Request} to ID3", request);
            await _id3Client.UpdateUserCareerAsync(contactCareer.UserId!, request, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Errors occurred during Id3 update contact career request with {@RecordId}", contactCareerId);
            throw;
        }
    }

    public async Task UpdateAccountAsync(string edpou, string fullName, CancellationToken cancellationToken = default)
    {
        var request = new Id3UpdateAccountRequest
        {
            FullName = fullName
        };

        await _id3Client.UpdateAccountAsync(edpou, request, cancellationToken);
    }

    public async Task<IAsyncDisposable> AcquireUserLockAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var locker = new Id3UserLocker(_distributedCache, $"Id3UserLock_{contactId}");
        return await locker.LockAsync(cancellationToken);
    }

    public async Task<IAsyncDisposable> AcquireContactCareerLockAsync(Guid contactId, CancellationToken cancellationToken = default)
    {
        var locker = new Id3UserLocker(_distributedCache, $"Id3ContactCareerLock_{contactId}");
        return await locker.LockAsync(cancellationToken);
    }

    public async Task ChangeContactLicenseAsync(Guid licenseId, Guid contactId, CancellationToken cancellationToken = default)
    {
        var license = await _dbContext.Licenses.FindAsync(licenseId, cancellationToken);
        if (license is null)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.license_not_found"));
        }

        var contact = await _dbContext.Contacts.FindAsync(contactId, cancellationToken);
        if (contact is null)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.contact_not_found"));
        }

        if (license.BtcLookup1Id is null)
        {
            throw new BusinessException(_localizationStorage.Get("id3.validation.license_contact_empty"));
        }

        await PutContactAsync(license.BtcLookup1Id.Value, cancellationToken);

        var request = new Id3ChangeUserLicenseRequest
        {
            UserId = contact.BtcBitrixId!,
            LicenseNumber = license.BtcUcdNumber!
        };
        await _id3Client.ChangeUserLicenseAsync(request, cancellationToken);
    }

    // TODO: Revert changes to transfer date/time values. We have to pass values in UTC.
    public async Task UpdateLicenseAsync(Guid licenseId, CancellationToken cancellationToken = default)
    {
        var license = await _dbContext.Licenses.Select(x => new
        {
            x.Id,
            x.BtcUcdNumber,
            x.BtcUcdTypeId,
            x.BtcUcdStartDate,
            x.BtcFinshDate,
            x.BtcUKDStageId,
            ProductCode = x.BtcUcdProduct!.Code
        })
        .FirstOrDefaultAsync(x => x.Id == licenseId, cancellationToken);
        if (license is null)
        {
            throw new EntityNotFoundException(nameof(BtcLicenses), licenseId);
        }

        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("E. Europe Standard Time");
        var request = new Id3UpdateLicenseRequest
        {
            Number = license.BtcUcdNumber,
            TypeId = license.BtcUcdTypeId,
            ProductCode = license.ProductCode,
            StartDate = license.BtcUcdStartDate is null
                ? string.Empty
                : TimeZoneInfo.ConvertTimeFromUtc(license.BtcUcdStartDate.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            EndDate = license.BtcFinshDate is null
                ? string.Empty
                : TimeZoneInfo.ConvertTimeFromUtc(license.BtcFinshDate.Value, timeZone)
                    .ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture),
            StageId = license.BtcUKDStageId
        };

        var response = await _id3Client.UpdateLicenseAsync(request, cancellationToken);
        if (response.IsFault())
        {
            throw new BusinessException(response.Errors!);
        }
    }

    public async Task GetLicenseLinkAsync(Guid licenseId, CancellationToken cancellationToken = default)
    {
        var license = await _dbContext.Licenses
            .Include(x => x.BtcUcdContact)
            .FirstOrDefaultAsync(x => x.Id == licenseId, cancellationToken);
        Throw.IfEntityNull(license, licenseId);

        if (license!.BtcUcdContactId is null)
        {
            throw new BusinessException("License contact is empty", ErrorCodes.Id3LicenseContactEmpty);
        }

        var request = new Id3LicenseLinkRequest
        {
            UserId = license.BtcUcdContact?.BtcBitrixId,
            ProductId = license.BtcUcdProductCode
        };
        var response = await _id3Client.GetLicenseLinkAsync(request, cancellationToken);
        if (response.IsFault())
        {
            throw new BusinessException(response.Errors!);
        }

        license.BtcUcdLink = response.Link;
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<string> GenerateJobCode(CancellationToken cancellationToken = default)
    {
        const string lockKey = "JobId3CodeGeneration";
        await using (await _distributedLock.AcquireLock(lockKey, cancellationToken: cancellationToken))
        {
            var lastNumber = _sysSettingsService.GetValue<int>(SysSettingsConst.JobId3CodeLastNumber);
            var generatedNumber = lastNumber.ToString();
            _sysSettingsService.SetValue(SysSettingsConst.JobId3CodeLastNumber, lastNumber + 1);
            return generatedNumber;
        }
    }
}
