using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Extensions;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3.Users;

public class CreateId3UserRequestValidator : AbstractValidator<CreateId3UserRequest>
{
    public CreateId3UserRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.FirstName).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.LastName).NotEmpty().WithJsonPropertyName();
    }
}
