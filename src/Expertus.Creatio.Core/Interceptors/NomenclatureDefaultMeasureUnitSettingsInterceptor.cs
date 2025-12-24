using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class NomenclatureDefaultMeasureUnitSettingsInterceptor : BaseEntityInterceptor<NomenclatureDefaultMeasureUnitSetting>
{
    private readonly IValidator<NomenclatureDefaultMeasureUnitSetting> _duplicateValidator;

    public NomenclatureDefaultMeasureUnitSettingsInterceptor(
        IValidator<NomenclatureDefaultMeasureUnitSetting> duplicateValidator)
    {
        _duplicateValidator = duplicateValidator;
    }

    public override async ValueTask BeforeSaveAsync(NomenclatureDefaultMeasureUnitSetting entity)
    {
        entity.SetDefaultCoefficient();
        await _duplicateValidator.ValidateAndThrowAsync(entity);
    }
}
