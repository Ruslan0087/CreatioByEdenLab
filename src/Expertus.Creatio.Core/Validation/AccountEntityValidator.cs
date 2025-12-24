using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Linq;

namespace Expertus.Creatio.Core.Validation;

public class AccountEntityValidator : AbstractValidator<Account>
{
    public AccountEntityValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        ClassLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.BtcEDRPOU1)
            .Must(edrpou => edrpou!.All(char.IsDigit))
            .WithMessage(localizationStorage.Get("validation.accounts.edrpou_not_digit"))
            .When(x => !string.IsNullOrEmpty(x.BtcEDRPOU1));

        RuleFor(x => x.BtcEDRPOU1)
            .Must(IsEdrpouLengthValid!)
            .WithMessage(localizationStorage.Get("validation.accounts.edrpou_not_correct_lenght"))
            .When(x => !string.IsNullOrEmpty(x.BtcEDRPOU1));

        RuleFor(x => x.BtcEDRPOU1).MustAsync(async (account, edrpou, ct) =>
            {
                var existingAccount = await dbContext.Accounts
                    .Where(x => x.BtcEDRPOU1 == edrpou && x.Id != account.Id)
                    .Select(x => x.Id)
                    .FirstOrDefaultAsync(ct);
                return existingAccount == default;
            }).WithMessage(localizationStorage.Get("validation.accounts.edrpou_duplicate"))
            .When(x => !string.IsNullOrEmpty(x.BtcEDRPOU1));
    }

    protected override void RaiseValidationException(ValidationContext<Account> context, ValidationResult result)
    {
        throw new Exception(result.Errors.First().ToString());
    }

    private bool IsEdrpouLengthValid(string edrpou)
    {
        return RegularExpressions.Exactly8Or10Or12Lenght.IsMatch(edrpou);
    }
}
