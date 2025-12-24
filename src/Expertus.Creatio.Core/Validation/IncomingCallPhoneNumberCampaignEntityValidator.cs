using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;

namespace Expertus.Creatio.Core.Validation;

public class IncomingCallPhoneNumberCampaignEntityValidator : AbstractValidator<IncomingCallPhoneNumberCampaign>
{
    public IncomingCallPhoneNumberCampaignEntityValidator(
        ILocalizationStorage localizationStorage,
        IDbContext dbContext)
    {
        RuleFor(x => x)
            .MustAsync(async (phoneNumber, _, ct) =>
            {
                return !await dbContext.IncomingCallPhoneNumberCampaigns.AnyAsync(
                    x => x.Id != phoneNumber.Id &&
                    x.NumberId == phoneNumber.NumberId);
            })
            .WithMessage(localizationStorage.Get("validation.incoming_call_phone_number.duplicate"));
    }

    protected override void RaiseValidationException(ValidationContext<IncomingCallPhoneNumberCampaign> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }
}
