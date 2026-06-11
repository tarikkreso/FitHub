namespace FitHub.Application.Modules.Admin.DynamicForms.Models;

public sealed record DynamicFormSummaryDto(string Key, string Title, string Description);

public sealed record DynamicFormDefinitionDto(
    string Key,
    string Title,
    string Description,
    IReadOnlyList<DynamicFormFieldDto> Fields);

public sealed record DynamicFormFieldDto(
    string Name,
    string Label,
    string Type,
    bool Required,
    IReadOnlyList<string>? Options = null,
    IReadOnlyList<string>? OptionValues = null,
    int? MinLength = null,
    int? MaxLength = null,
    string? AutocompleteSource = null);

public sealed record DynamicFormSubmissionDto(
    int Id,
    string FormKey,
    string Summary,
    IReadOnlyDictionary<string, string?> Values,
    string SubmittedBy,
    DateTime CreatedAtUtc);
