using Expertus.Creatio.Contracts.Public.Id3.Orders;
using Expertus.Creatio.Core.Extensions;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3.Orders;

public class CreateId3OrderLotParticipantRequestValidator : AbstractValidator<CreateId3OrderLotParticipantRequest>
{
    public CreateId3OrderLotParticipantRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.FirstName).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.LastName).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithJsonPropertyName();
        RuleFor(x => x.Phone).NotEmpty().WithJsonPropertyName();
    }
}
