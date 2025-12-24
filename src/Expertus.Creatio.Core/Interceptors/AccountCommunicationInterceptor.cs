using Edenlab.Creatio.Abstractions.Exceptions;
using Edenlab.Creatio.Abstractions.Services;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Validation;
using Expertus.Creatio.Data;
using Expertus.Creatio.Data.Entities;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class AccountCommunicationInterceptor : BaseEntityInterceptor<AccountCommunication>
{
    private readonly IDbContext _dbContext;
    private readonly ILocalizationStorage _localizationStorage;
    private readonly IAccountCommunicationValidator _accountCommunicationValidator;

    public AccountCommunicationInterceptor(
        IDbContext dbContext,
        ILocalizationStorage localizationStorage,
        IAccountCommunicationValidator accountCommunicationValidator)
    {
        _dbContext = dbContext;
        _localizationStorage = localizationStorage;
        _accountCommunicationValidator = accountCommunicationValidator;
    }

    public override ValueTask BeforeSaveAsync(AccountCommunication entity)
    {
        if (entity.CommunicationTypeId == DbConst.Communication.Types.Web)
        {
            _accountCommunicationValidator.ValidateWeb(entity.Number);
        }

        return default;
    }

    public override async ValueTask BeforeDeleteAsync(AccountCommunication entity)
    {
        await CheckCanDeletePrimaryEmailAsync(entity);
    }

    private async Task CheckCanDeletePrimaryEmailAsync(AccountCommunication entity)
    {
        if (entity.CommunicationTypeId == DbConst.Communication.Types.PrimaryEmail &&
            await GetIsAdditionalEmailExistsAsync(entity))
        {
            throw new BusinessException(_localizationStorage.Get("validation.account_communications.additional_email_exists"));
        }
    }

    private async Task<bool> GetIsAdditionalEmailExistsAsync(AccountCommunication entity)
    {
        return await _dbContext.AccountCommunications.AnyAsync(x =>
            x.AccountId == entity.AccountId &&
            x.CommunicationTypeId == DbConst.Communication.Types.AdditionalEmail);
    }
}
