using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Validation;

public class LotOrganizationEntityValidator : AbstractValidator<BtcLotOrganization>
{
    private readonly IDbContext _dbContext;

    public LotOrganizationEntityValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        RuleFor(x => x.IsOnlineSaleAllowed)
            .MustAsync(IsOnlineSaleAllowedUniqueAsync)
            .WithMessage(localizationStorage.Get("validation.lots.online_sale_allowed_duplicate"))
            .When(x => x.IsOnlineSaleAllowed);
    }

    protected override void RaiseValidationException(ValidationContext<BtcLotOrganization> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }

    private async Task<bool> IsOnlineSaleAllowedUniqueAsync(BtcLotOrganization lotOrganization, bool onlineSaleAllowed, CancellationToken ct)
    {
        return !await _dbContext.BtcLotOrganizations
            .Where(x => x.BtcBtcLotId == lotOrganization.BtcBtcLotId && x.IsOnlineSaleAllowed && x.Id != lotOrganization.Id)
            .AnyAsync(ct);
    }
}
