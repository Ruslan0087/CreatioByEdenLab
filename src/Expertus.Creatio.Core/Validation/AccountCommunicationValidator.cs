using Edenlab.Creatio.Abstractions.Services;
using Expertus.Creatio.Abstractions.Validation;
using FluentValidation;
using System;

namespace Expertus.Creatio.Core.Validation;

public class AccountCommunicationValidator : IAccountCommunicationValidator
{
    private readonly ILocalizationStorage _localizationStorage;

    public AccountCommunicationValidator(ILocalizationStorage localizationStorage)
    {
        _localizationStorage = localizationStorage;
    }

    public void ValidateWeb(string? web)
    {
        if (string.IsNullOrEmpty(web))
        {
            return;
        }

        var valid = Uri.TryCreate(web, UriKind.Absolute, out var uriResult)
            && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);

        if (!valid)
        {
            throw new ValidationException(_localizationStorage.Get("validation.account_communications.invalid_url"));
        }
    }
}
