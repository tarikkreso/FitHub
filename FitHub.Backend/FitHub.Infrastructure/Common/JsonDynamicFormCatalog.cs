using System.Text.Json;
using System.Text.Json.Serialization;
using FitHub.Application.Modules.Admin.DynamicForms;
using FitHub.Application.Modules.Admin.DynamicForms.Models;
using Microsoft.Extensions.Logging;

namespace FitHub.Infrastructure.Common;

/// <summary>
/// Loads dynamic form definitions from a JSON file (path configured via
/// "DynamicForms:ConfigPath", default "Configuration/dynamic-forms.json").
/// The file is read once at startup and cached.
/// </summary>
public sealed class JsonDynamicFormCatalog : IDynamicFormCatalog
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true
    };

    private readonly IReadOnlyList<DynamicFormDefinitionDto> _forms;

    public JsonDynamicFormCatalog(string configPath, ILogger<JsonDynamicFormCatalog> logger)
    {
        _forms = Load(configPath, logger);
    }

    public IReadOnlyList<DynamicFormDefinitionDto> Forms => _forms;

    public DynamicFormDefinitionDto? Find(string key) =>
        _forms.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));

    private static IReadOnlyList<DynamicFormDefinitionDto> Load(string configPath, ILogger logger)
    {
        if (!File.Exists(configPath))
        {
            logger.LogError("Dynamic form catalog file was not found at {ConfigPath}. No forms will be available.", configPath);
            return [];
        }

        try
        {
            using var stream = File.OpenRead(configPath);
            var file = JsonSerializer.Deserialize<CatalogFile>(stream, SerializerOptions);

            var forms = file?.Forms?
                .Select(form => new DynamicFormDefinitionDto(
                    form.Key,
                    form.Title,
                    form.Description,
                    form.Fields
                        .Select(field => new DynamicFormFieldDto(
                            field.Name,
                            field.Label,
                            field.Type,
                            field.Required,
                            field.Options,
                            field.OptionValues,
                            field.MinLength,
                            field.MaxLength,
                            field.AutocompleteSource))
                        .ToList()))
                .ToList() ?? [];

            logger.LogInformation("Loaded {Count} dynamic form definition(s) from {ConfigPath}.", forms.Count, configPath);
            return forms;
        }
        catch (JsonException ex)
        {
            logger.LogError(ex, "Dynamic form catalog at {ConfigPath} is not valid JSON. No forms will be available.", configPath);
            return [];
        }
    }

    // Shapes matching the JSON file; kept private so the public contract stays the DTOs.
    private sealed class CatalogFile
    {
        public List<FormEntry>? Forms { get; init; }
    }

    private sealed class FormEntry
    {
        public string Key { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public List<FieldEntry> Fields { get; init; } = [];
    }

    private sealed class FieldEntry
    {
        public string Name { get; init; } = string.Empty;
        public string Label { get; init; } = string.Empty;
        public string Type { get; init; } = "text";
        public bool Required { get; init; }
        public List<string>? Options { get; init; }
        public List<string>? OptionValues { get; init; }
        public int? MinLength { get; init; }
        public int? MaxLength { get; init; }
        public string? AutocompleteSource { get; init; }
    }
}
