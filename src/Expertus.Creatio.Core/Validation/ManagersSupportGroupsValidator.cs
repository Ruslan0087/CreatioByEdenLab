using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System;
using System.Linq;

namespace Expertus.Creatio.Core.Validation;

public class ManagersSupportGroupsValidator : AbstractValidator<BtcManagersSupportGroups>
{
    public ManagersSupportGroupsValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        RuleFor(x => x)
            .MustAsync(async (group, _, ct) =>
            {
                var exisitingGroups = await dbContext.ManagersSupportGroups.FirstOrDefaultAsync(
                    x => x.BtcContactId == group.BtcContactId && x.BtcBtcSupportGroupsContactId == group.BtcBtcSupportGroupsContactId);
                return exisitingGroups is null;
            })
            .WithMessage(localizationStorage.Get("validation.managers-support-groups.duplicate"));
    }

    protected override void RaiseValidationException(ValidationContext<BtcManagersSupportGroups> context, ValidationResult result)
    {
        throw new Exception(result.Errors.First().ToString());
    }
}
