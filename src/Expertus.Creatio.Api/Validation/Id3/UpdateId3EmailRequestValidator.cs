using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Data.Integrations.Id3;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3;

public class UpdateId3EmailRequestValidator : AbstractValidator<UpdateId3EmailRequest>
{
    public UpdateId3EmailRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Email).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.EmailRequired);
        RuleFor(x => x.EmailNew).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.EmailNewRequired);
        RuleFor(x => x.EmailChangeLink).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.EmailChangeLinkRequired);
        RuleFor(x => x.Email).EmailAddress().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.EmailInvalid);
        RuleFor(x => x.EmailNew).EmailAddress().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.EmailNewInvalid);
    }
}
