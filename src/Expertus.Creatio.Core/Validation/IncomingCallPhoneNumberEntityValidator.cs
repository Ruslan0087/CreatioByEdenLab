using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;

namespace Expertus.Creatio.Core.Validation;

public class IncomingCallPhoneNumberEntityValidator : AbstractValidator<IncomingCallPhoneNumber>
{
    public IncomingCallPhoneNumberEntityValidator(
        ILocalizationStorage localizationStorage,
        IDbContext dbContext)
    {
        RuleFor(x => x)
            .MustAsync(async (phoneNumber, _, ct) =>
            {
                return !await dbContext.IncomingCallPhoneNumbers.AnyAsync(
                    x => x.Id != phoneNumber.Id &&
                    x.Number == phoneNumber.Number);
            })
            .WithMessage(localizationStorage.Get("validation.incoming_call_phone_number.duplicate"));
    }

    protected override void RaiseValidationException(ValidationContext<IncomingCallPhoneNumber> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }
}
