using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Data.Integrations.Id3;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3;

public class UpdateId3UserCareersRequestValidator : AbstractValidator<UpdateId3UserCareersRequest>
{
    public UpdateId3UserCareersRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Edpou).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.Validation);
        RuleFor(x => x.Company).NotEmpty().WithJsonPropertyName().WithErrorCode(Id3Constants.ErrorCodes.Validation);
    }
}
