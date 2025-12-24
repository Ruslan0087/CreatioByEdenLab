using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class AccountBillingInfoFilesInterceptor : BaseEntityInterceptor<AccountBillingInfoFile>
{
    private readonly IValidator<AccountBillingInfoFile> _duplicateValidator;

    public AccountBillingInfoFilesInterceptor(
        IValidator<AccountBillingInfoFile> duplicateValidator)
    {
        _duplicateValidator = duplicateValidator;
    }

    public override async ValueTask BeforeInsertAsync(AccountBillingInfoFile entity)
    {
        if (entity.AccountBillingInfoId is not null && !string.IsNullOrEmpty(entity.Tag))
        {
            await _duplicateValidator.ValidateAndThrowAsync(entity);
        }
    }
}
