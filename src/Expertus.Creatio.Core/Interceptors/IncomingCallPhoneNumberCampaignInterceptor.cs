using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class IncomingCallPhoneNumberCampaignInterceptor : BaseEntityInterceptor<IncomingCallPhoneNumberCampaign>
{
    private readonly IValidator<IncomingCallPhoneNumberCampaign> _validator;

    public IncomingCallPhoneNumberCampaignInterceptor(
        IValidator<IncomingCallPhoneNumberCampaign> validator)
    {
        _validator = validator;
    }

    public override async ValueTask BeforeSaveAsync(IncomingCallPhoneNumberCampaign entity)
    {
        await _validator.ValidateAndThrowAsync(entity);
    }
}
