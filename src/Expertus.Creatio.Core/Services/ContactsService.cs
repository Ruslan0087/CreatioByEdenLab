using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Repositories;
using Expertus.Creatio.Abstractions.Services;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Services;

public class ContactsService : IContactsService
{
    private readonly IDbContext _dbContext;
    private readonly ISysSettingsService _sysSettingsService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<ContactsService> _logger;
    private readonly IContactsRepository _contactsRepository;

    public ContactsService(
        IDbContext dbContext,
        ISysSettingsService sysSettingsService,
        IDateTimeService dateTimeService,
        ILogger<ContactsService> logger,
        IContactsRepository contactsRepository)
    {
        _dbContext = dbContext;
        _sysSettingsService = sysSettingsService;
        _dateTimeService = dateTimeService;
        _logger = logger;
        _contactsRepository = contactsRepository;
    }

    public async Task SetUserIdAsync(Contact contact, CancellationToken cancellationToken = default)
    {
        var lastUserId = _sysSettingsService.GetValue<int>(SysSettingsConst.BtcLastUserId);
        if (lastUserId == 0)
        {
            lastUserId = await FindMaxUserIdAsync();
            _logger.LogWarning("Find Maximum User Id by Contact Id: {@ContactId}, BtcBitrixId: {@lastUserId}", contact.Id, lastUserId);
        }

        var newLastUserId = await _contactsRepository.IncrementUserIdAsync();
        contact.SetUserId(newLastUserId);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<int> FindMaxUserIdAsync()
    {
        var userIds = await _dbContext.Contacts
            .Where(x => x.CreatedOn > _dateTimeService.UtcNow.AddDays(-10) && x.BtcBitrixId != null)
            .Select(x => x.BtcBitrixId)
            .ToListAsync();

        var numberIds = userIds
            .Where(x => !string.IsNullOrWhiteSpace(x) && x.All(char.IsDigit))
            .Select(x => Convert.ToInt32(x));

        return numberIds.Any() ? numberIds.Max() : 0;
    }
}
