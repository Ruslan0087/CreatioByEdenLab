using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Edenlab.Creatio.MessageBus;
using Expertus.Creatio.Abstractions;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Contracts.Messages;
using Expertus.Creatio.Contracts.Messages.Esputnik;
using Expertus.Creatio.Core.Features.CodeGeneration.Commands;
using Expertus.Creatio.Core.Features.ContactDirections.Commands;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class ContactsInterceptor : BaseEntityInterceptor<Contact>
{
    private readonly ICreatioBus _creatioBus;
    private readonly IValidator<Contact> _validator;
    private readonly IMediator _mediator;
    private readonly IDistributedCache _distributedCache;
    private readonly IEventPublisher _eventPublisher;
    private readonly IDbContext _dbContext;
    private readonly ILogger<ContactsInterceptor> _logger;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDateTimeService _dateTimeService;
    private readonly IContactsService _contactsService;

    public ContactsInterceptor(
        ICreatioBus creatioBus,
        IValidator<Contact> validator,
        IMediator mediator,
        IDistributedCache distributedCache,
        IEventPublisher eventPublisher,
        IDbContext dbContext,
        ILogger<ContactsInterceptor> logger,
        ISysSettingsService sysSettingsService,
        IDateTimeService dateTimeService,
        IContactsService contactsService)
    {
        _creatioBus = creatioBus;
        _validator = validator;
        _mediator = mediator;
        _distributedCache = distributedCache;
        _eventPublisher = eventPublisher;
        _dbContext = dbContext;
        _logger = logger;
        _sysSettingsService = sysSettingsService;
        _dateTimeService = dateTimeService;
        _contactsService = contactsService;
    }

    public override async ValueTask BeforeInsertAsync(Contact entity)
    {
        _logger.LogWarning("Start BeforeInsertAsync Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        SetCustomerTypeId(entity);
        _logger.LogWarning("After SetCustomerTypeId Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        await SetJobIdFromId3Async(entity);
        _logger.LogWarning("After SetJobIdFromId3Async Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        await SetPinCodeAsync(entity);
        _logger.LogWarning("After SetPinCodeAsync Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        _logger.LogWarning("Finish BeforeInsertAsync");
    }

    public override async ValueTask AfterInsertAsync(Contact entity)
    {
        _logger.LogWarning("Start AfterInsert Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        await SubscribeContactByJobAsync(entity);
        _logger.LogWarning("After SubscribeContactByJobAsync Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        await _eventPublisher.ContactCreated(entity);
        _logger.LogWarning("After ContactCreated Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        _logger.LogWarning("Finish AfterInsertAsync");
    }

    public override async ValueTask AfterUpdateAsync(Contact entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        _logger.LogWarning("Start AfterInsert Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        if (IsEsputnikColumnsChanged(changedProperties))
        {
            _logger.LogWarning("Esputnik column was changed");
            await _creatioBus.Publish(new AddUpdateEsputnikContact
            {
                ContactId = entity.Id
            });
        }

        _logger.LogWarning("Before UpdateInId3Async Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        await UpdateInId3Async(entity, changedProperties);
        _logger.LogWarning("After UpdateInId3Async Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);

        if (changedProperties.Any(x => x.Property.Name == nameof(Contact.JobId)))
        {
            _logger.LogWarning("Change JobId Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
            await SubscribeContactByJobAsync(entity);
            _logger.LogWarning("After SubscribeContactByJobAsync Contact: First name:{@GivenName}, Email: {@Email}, UserId: {@UserId}", entity.GivenName, entity.Email, entity.BtcBitrixId);
        }

        _logger.LogWarning("Finish AfterUpdateAsync");
    }

    public override async ValueTask BeforeSaveAsync(Contact entity)
    {
        _logger.LogWarning("Start BeforeSaveAsync");
        await _validator.ValidateAndThrowAsync(entity);
        _logger.LogWarning("Finish BeforeSaveAsync");
        await _contactsService.SetUserIdAsync(entity);
    }

    private async Task SubscribeContactByJobAsync(Contact entity)
    {
        if (entity.JobId is not null)
        {
            await _mediator.Send(new SubscribeContactByJobCommand(entity.Id, entity.JobId.Value));
        }
    }

    private bool IsEsputnikColumnsChanged(IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        return changedProperties.Any(
            x => x.Property.Name.In(
                nameof(Contact.GivenName),
                nameof(Contact.Surname),
                nameof(Contact.MiddleName),
                nameof(Contact.JobId),
                nameof(Contact.MobilePhone),
                nameof(Contact.Email)));
    }

    private void SetCustomerTypeId(Contact contact)
    {
        if (contact.TypeId != DbConst.Contacts.Types.Employee)
        {
            contact.TypeId = DbConst.Contacts.Types.Customer;
        }
    }

    private async Task UpdateInId3Async(Contact contact, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        var isFromId3 = await _distributedCache.GetStringAsync($"Id3UserLock_{contact.Id}");
        if (!string.IsNullOrEmpty(isFromId3))
        {
            return;
        }

        if (changedProperties.Any(
            x => x.Property.Name.In(
                nameof(Contact.Surname),
                nameof(Contact.GivenName),
                nameof(Contact.MiddleName),
                nameof(Contact.BirthDate),
                nameof(Contact.MobilePhone),
                nameof(Contact.AccountId),
                nameof(Contact.JobId))))
        {
            await _creatioBus.Publish(new Id3UpdateContact
            {
                ContactId = contact.Id
            });
        }
    }

    private async Task SetJobIdFromId3Async(Contact contact)
    {
        if (string.IsNullOrEmpty(contact.BtcJobId3) || contact.JobId is not null)
        {
            return;
        }

        var jobId = await _dbContext.Jobs
            .Where(x => x.BtcJobId3 == contact.BtcJobId3)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();
        contact.JobId = jobId;
    }

    private async Task SetPinCodeAsync(Contact contact)
    {
        if (!string.IsNullOrEmpty(contact.BtcPINCode))
        {
            return;
        }

        var pinCode = await _mediator.Send(new GeneratePinCodeCommand());
        contact.SetPinCode(pinCode);
    }
}
