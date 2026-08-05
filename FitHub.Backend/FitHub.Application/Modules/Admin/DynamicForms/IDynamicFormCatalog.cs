using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms;

/// <summary>
/// Source of dynamic form definitions. Backed by a JSON configuration file so
/// forms can be added or changed without recompiling the application.
/// </summary>
public interface IDynamicFormCatalog
{
    IReadOnlyList<DynamicFormDefinitionDto> Forms { get; }

    DynamicFormDefinitionDto? Find(string key);
}
