using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Validation;

public class AccountBillingInfoFileEntityValidator : AbstractValidator<AccountBillingInfoFile>
{
    private readonly IDbContext _dbContext;

    public AccountBillingInfoFileEntityValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        RuleFor(x => x)
            .MustAsync(IsRecordNotExists)
            .WithMessage(localizationStorage.Get("validation.account_billing_info.file_duplicate"));
    }

    protected override void RaiseValidationException(ValidationContext<AccountBillingInfoFile> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }

    private async Task<bool> IsRecordNotExists(AccountBillingInfoFile entity, CancellationToken cancellationToken)
    {
        var recordExists = await _dbContext.AccountBillingInfoFiles.AnyAsync(
            x => x.AccountBillingInfoId == entity.AccountBillingInfoId && x.Tag == entity.Tag,
            cancellationToken);
        return !recordExists;
    }
}
