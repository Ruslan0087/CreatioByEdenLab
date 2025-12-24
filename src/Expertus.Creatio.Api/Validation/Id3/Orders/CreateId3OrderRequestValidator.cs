using Expertus.Creatio.Contracts.Public.Id3.Orders;
using Expertus.Creatio.Core.Extensions;
using FluentValidation;

namespace Expertus.Creatio.Api.Validation.Id3.Orders;

public class CreateId3OrderRequestValidator : AbstractValidator<CreateId3OrderRequest>
{
    public CreateId3OrderRequestValidator()
    {
        ClassLevelCascadeMode = CascadeMode.Stop;
        RuleFor(x => x.Number).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.OnlinePay).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.FirstName).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.LastName).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().WithJsonPropertyName();
        RuleFor(x => x.Phone).NotEmpty().WithJsonPropertyName();
        RuleFor(x => x.Items).NotEmpty().WithJsonPropertyName();
        RuleForEach(x => x.Items).SetValidator(new CreateId3OrderLotRequestValidator());
    }
}
