using Edenlab.Creatio.EntityFramework;
using Edenlab.Creatio.EntityFramework.ChangeTracking;
using Edenlab.Creatio.EntityFramework.Interception;
using Expertus.Creatio.Abstractions.Persistence;
using Expertus.Creatio.Abstractions.Validation;
using Expertus.Creatio.Core.Features.CodeGeneration.Commands;
using Expertus.Creatio.Data.Entities;
using FluentValidation;
using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Expertus.Creatio.Core.Interceptors;

public class AccountsInterceptor : BaseEntityInterceptor<Account>
{
    private readonly IValidator<Account> _validator;
    private readonly IAccountValidator _accountValidator;
    private readonly IDbContext _dbContext;
    private readonly IMediator _mediator;

    public AccountsInterceptor(
        IValidator<Account> validator,
        IAccountValidator accountValidator,
        IDbContext dbContext,
        IMediator mediator)
    {
        _validator = validator;
        _accountValidator = accountValidator;
        _dbContext = dbContext;
        _mediator = mediator;
    }

    public override async ValueTask BeforeUpdateAsync(Account entity, IReadOnlyCollection<EntityTrackableProperty> changedProperties)
    {
        if (changedProperties.Any(x => x.Property.Name == nameof(Account.BtcLegalFormLookupId)))
        {
            await SetIsBudgetAsync(entity);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Account.BtcDRFO1)))
        {
            _accountValidator.ValidateDRFO(entity.BtcDRFO1);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Account.BtcIPN)))
        {
            _accountValidator.ValidateIPN(entity.BtcIPN);
        }

        if (changedProperties.Any(x => x.Property.Name == nameof(Account.BtcEDRPOU1)) &&
            !string.IsNullOrWhiteSpace(entity.BtcEDRPOU1))
        {
            entity.BtcEDRPOUCode = entity.BtcEDRPOU1;
        }

        await _validator.ValidateAndThrowAsync(entity);
    }

    public override async ValueTask BeforeInsertAsync(Account entity)
    {
        _accountValidator.ValidateDRFO(entity.BtcDRFO1);
        _accountValidator.ValidateIPN(entity.BtcIPN);

        await SetIsBudgetAsync(entity);

        if (!string.IsNullOrWhiteSpace(entity.BtcEDRPOU1))
        {
            entity.BtcEDRPOUCode = entity.BtcEDRPOU1;
        }

        await _validator.ValidateAndThrowAsync(entity);
        await SetPinCodeAsync(entity);
    }

    public override async ValueTask BeforeDeleteAsync(Account entity)
    {
        if (!string.IsNullOrEmpty(entity.BtcPIN))
        {
            await DeletePinCodesAsync(entity.BtcPIN!);
        }
    }

    private async Task SetIsBudgetAsync(Account account)
    {
        if (account.BtcLegalFormLookupId is null)
        {
            account.BtcBudget = false;
        }

        account.BtcBudget = await _dbContext.LegalForms
            .Where(x => x.Id == account.BtcLegalFormLookupId)
            .Select(x => x.IsBudgetary)
            .FirstOrDefaultAsync();
    }

    private async Task DeletePinCodesAsync(string pinCode)
    {
        var pinCodes = await _dbContext.PinCodes.Where(x => x.BtcPinCode == pinCode).ToListAsync();
        _dbContext.PinCodes.RemoveRange(pinCodes);

        await _dbContext.SaveChangesAsync();
    }

    private async Task SetPinCodeAsync(Account account)
    {
        if (!string.IsNullOrEmpty(account.BtcPIN))
        {
            return;
        }

        var pinCode = await _mediator.Send(new GeneratePinCodeCommand());
        account.SetPinCode(pinCode);
    }
}
