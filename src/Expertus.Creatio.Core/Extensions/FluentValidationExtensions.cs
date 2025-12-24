using FluentValidation;
using System.Text.Json.Serialization;

namespace Expertus.Creatio.Core.Extensions;

public static class FluentValidationExtensions
{
    public static IRuleBuilderOptions<T, TProperty> WithJsonPropertyName<T, TProperty>(this IRuleBuilderOptions<T, TProperty> rule)
    {
        var member = DefaultValidatorOptions.Configurable(rule).Member;
        var attributes = member.GetCustomAttributes(true);
        foreach (System.Attribute attribute in attributes)
        {
            if (attribute is not JsonPropertyNameAttribute jsonPropertyNameAttribute)
            {
                continue;
            }

            rule.WithName(jsonPropertyNameAttribute.Name);
            break;
        }

        return rule;
    }
}
