using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Extensions;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3;

public class UpdateId3UserRequestValidator : AbstractValidator<UpdateId3UserRequest>
{
    public UpdateId3UserRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.GivenName).NotEmpty().WithJsonPropertyName();
    }
}
