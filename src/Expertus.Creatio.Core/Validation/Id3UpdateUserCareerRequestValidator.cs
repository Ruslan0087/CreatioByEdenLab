using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Data.Integrations.Id3;
using Expertus.Creatio.Data.Integrations.Id3.Users;
using FluentValidation;

namespace Expertus.Creatio.Core.Validation;

public class Id3UpdateUserCareerRequestValidator : AbstractValidator<Id3UpdateUserCareerRequest>
{
    public Id3UpdateUserCareerRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Edpou).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.Validation);
        RuleFor(x => x.Company).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.Validation);
    }
}
