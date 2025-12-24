using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Validation;
using FluentValidation;
using System;

namespace Expertus.Creatio.Core.Validation;

public class AccountValidator : IAccountValidator
{
    private readonly ILocalizationStorage _localizationStorage;

    public AccountValidator(ILocalizationStorage localizationStorage)
    {
        _localizationStorage = localizationStorage;
    }

    public void ValidateDRFO(string? drfo)
    {
        if (string.IsNullOrEmpty(drfo))
        {
            return;
        }

        var drfoSpan = drfo.AsSpan();
        if (drfoSpan.Length != 10)
        {
            throw new ValidationException(_localizationStorage.Get("validation.accounts.drfo_invalid_length"));
        }

        foreach (var drfoChar in drfoSpan)
        {
            if (!char.IsNumber(drfoChar))
            {
                throw new ValidationException(_localizationStorage.Get("validation.accounts.drfo_invalid_symbol"));
            }
        }
    }

    public void ValidateIPN(string? ipn)
    {
        if (string.IsNullOrEmpty(ipn))
        {
            return;
        }

        var ipnSpan = ipn.AsSpan();
        if (ipnSpan.Length < 8 || ipnSpan.Length > 12)
        {
            throw new ValidationException(_localizationStorage.Get("validation.accounts.ipn_invalid_length"));
        }

        foreach (var ipnChar in ipnSpan)
        {
            if (!char.IsNumber(ipnChar))
            {
                throw new ValidationException(_localizationStorage.Get("validation.accounts.ipn_invalid_symbol"));
            }
        }
    }
}
