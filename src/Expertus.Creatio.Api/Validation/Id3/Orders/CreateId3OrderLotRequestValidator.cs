using Expertus.Creatio.Contracts.Public.Id3.Orders;
using Expertus.Creatio.Core.Extensions;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3.Orders;

public class CreateId3OrderLotRequestValidator : AbstractValidator<CreateId3OrderLotRequest>
{
    public CreateId3OrderLotRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Id).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.StartDate).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.Participant).SetValidator(new CreateId3OrderLotParticipantRequestValidator()!);
    }
}
