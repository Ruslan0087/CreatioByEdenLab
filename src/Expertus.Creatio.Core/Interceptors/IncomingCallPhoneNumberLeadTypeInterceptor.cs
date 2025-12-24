using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class IncomingCallPhoneNumberLeadTypeInterceptor : BaseEntityInterceptor<IncomingCallPhoneNumberLeadType>
{
    private readonly IValidator<IncomingCallPhoneNumberLeadType> _validator;

    public IncomingCallPhoneNumberLeadTypeInterceptor(
        IValidator<IncomingCallPhoneNumberLeadType> validator)
    {
        _validator = validator;
    }

    public override async ValueTask BeforeSaveAsync(IncomingCallPhoneNumberLeadType entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }
}
