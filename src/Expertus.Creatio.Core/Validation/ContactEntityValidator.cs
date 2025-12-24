using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Validation;

public class ContactEntityValidator : AbstractValidator<Contact>
{
    private readonly IDbContext _dbContext;
    private readonly ISessionDistributedCache _sessionDistributedCache;
    private const string CachePrefix = "MergeDuplicaionOperation";

    public ContactEntityValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        ISessionDistributedCache sessionDistributedCache)
    {
        _dbContext = dbContext;
        _sessionDistributedCache = sessionDistributedCache;
        RuleFor(x => x.Email!)
            .MustAsync(IsEmailUniqueAsync)
            .WithMessage(localizationStorage.Get("validation.contacts.email_duplicate"))
            .When(x => !string.IsNullOrEmpty(x.Email));
    }

    protected override void RaiseValidationException(ValidationContext<Contact> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }

    private async Task<bool> IsEmailUniqueAsync(Contact contact, string email, CancellationToken ct)
    {
        var existsAccount = await _dbContext.Accounts
            .Where(x => x.BtcMainEmail == email)
            .AnyAsync(ct);
        if (existsAccount)
        {
            return false;
        }

        if (await IsDeduplicationExecutingAsync(contact.Id))
        {
            return true;
        }

        var existsContact = await _dbContext.Contacts
            .Where(x => x.Email == email && x.Id != contact.Id)
            .AnyAsync(ct);
        return !existsContact;
    }

    private async Task<bool> IsDeduplicationExecutingAsync(Guid contactId)
    {
        var value = await _sessionDistributedCache.GetAsync<List<Guid>>(CachePrefix);
        return value?.Contains(contactId) ?? false;
    }
}
