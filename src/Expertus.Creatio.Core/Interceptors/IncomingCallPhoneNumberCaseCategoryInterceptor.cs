using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class IncomingCallPhoneNumberCaseCategoryInterceptor : BaseEntityInterceptor<IncomingCallPhoneNumberCaseCategory>
{
    private readonly IValidator<IncomingCallPhoneNumberCaseCategory> _validator;

    public IncomingCallPhoneNumberCaseCategoryInterceptor(
        IValidator<IncomingCallPhoneNumberCaseCategory> validator)
    {
        _validator = validator;
    }

    public override async ValueTask BeforeSaveAsync(IncomingCallPhoneNumberCaseCategory entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }
}
