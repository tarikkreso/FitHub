using System.Text.RegularExpressions;
using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms;

public static partial class DynamicFormPayloadValidator
{
    public static void Validate(DynamicFormDefinitionDto definition, IReadOnlyDictionary<string, string?> values)
    {
        var errors = new List<string>();

        foreach (var field in definition.Fields)
        {
            values.TryGetValue(field.Name, out var rawValue);
            var value = rawValue?.Trim();

            if (field.Required && string.IsNullOrWhiteSpace(value))
            {
                errors.Add($"{field.Label} is required.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(value))
            {
                continue;
            }

            if (field.MinLength.HasValue && value.Length < field.MinLength.Value)
            {
                errors.Add($"{field.Label} must be at least {field.MinLength.Value} characters.");
            }

            if (field.MaxLength.HasValue && value.Length > field.MaxLength.Value)
            {
                errors.Add($"{field.Label} must be at most {field.MaxLength.Value} characters.");
            }

            if (field.Type.Equals("email", StringComparison.OrdinalIgnoreCase) && !EmailRegex().IsMatch(value))
            {
                errors.Add($"{field.Label} must be a valid email address.");
            }

            if (field.Type.Equals("select", StringComparison.OrdinalIgnoreCase) && field.OptionValues is { Count: > 0 })
            {
                if (!field.OptionValues.Contains(value))
                {
                    errors.Add($"{field.Label} contains an unsupported option.");
                }
            }

            if (field.Type.Equals("autocomplete", StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(field.AutocompleteSource)
                && !DynamicFormOptionsCatalog.IsValidOption(field.AutocompleteSource, value))
            {
                errors.Add($"{field.Label} must be selected from the autocomplete options.");
            }
        }

        if (errors.Count > 0)
        {
            throw new ValidationException(string.Join(" ", errors));
        }
    }

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase)]
    private static partial Regex EmailRegex();
}
