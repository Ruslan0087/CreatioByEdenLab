using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class IncomingCallPhoneNumberInterceptor : BaseEntityInterceptor<IncomingCallPhoneNumber>
{
    private readonly IValidator<IncomingCallPhoneNumber> _validator;

    public IncomingCallPhoneNumberInterceptor(
        IValidator<IncomingCallPhoneNumber> validator)
    {
        _validator = validator;
    }

    public override async ValueTask BeforeSaveAsync(IncomingCallPhoneNumber entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }
}
