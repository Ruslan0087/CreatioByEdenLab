using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using FluentValidation.Results;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Validation;

public class NomenclatureDefaultMeasureUnitSettingValidator : AbstractValidator<NomenclatureDefaultMeasureUnitSetting>
{
    private readonly IDbContext _dbContext;

    public NomenclatureDefaultMeasureUnitSettingValidator(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage)
    {
        _dbContext = dbContext;
        RuleFor(x => x)
            .MustAsync(IsRecordNotExistsAsync)
            .WithMessage(localizationStorage.Get("validation.nomenclature_default_measure_unit_setting.record_duplicate"));
    }

    protected override void RaiseValidationException(ValidationContext<NomenclatureDefaultMeasureUnitSetting> context, ValidationResult result)
    {
        throw new ValidationException(result.ToString(), result.Errors);
    }

    private async Task<bool> IsRecordNotExistsAsync(NomenclatureDefaultMeasureUnitSetting record, CancellationToken ct)
    {
        var existedRecord = await _dbContext.NomenclatureDefaultMeasureUnitSettings
            .AnyAsync(x => x.Id != record.Id
                && x.NomenclatureTypeId == record.NomenclatureTypeId
                && x.BaseUnitId == record.BaseUnitId);

        return !existedRecord;
    }
}
