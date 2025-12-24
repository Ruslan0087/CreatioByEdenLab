using Expertus.Creatio.Contracts.Public.Id3.Users;
using Expertus.Creatio.Core.Extensions;
using Expertus.Creatio.Data.Integrations.Id3;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3;

public class UpdateId3UserDirectionRequestValidator : AbstractValidator<UpdateId3UserDirectionRequest>
{
    public UpdateId3UserDirectionRequestValidator()
    {
        RuleFor(x => x.DirectionId)
            .NotEmpty()
            .WithJsonPropertyName()
            .WithErrorCode(Id3Constants.ErrorCodes.DirectionNotFound);
    }
}
