using FitHub.Application.Modules.Admin.DynamicForms.Models;

namespace FitHub.Application.Modules.Admin.DynamicForms;

public static class DynamicFormCatalog
{
    public static readonly IReadOnlyList<DynamicFormDefinitionDto> Forms =
    [
        new(
            "fitness-center",
            "Fitness center",
            "Manage core fitness center data.",
            [
                new("name", "Name", "text", true, MinLength: 2, MaxLength: 120),
                new("city", "City", "autocomplete", true, MinLength: 2, MaxLength: 80, AutocompleteSource: "cities"),
                new("location", "Address", "text", true, MinLength: 2, MaxLength: 180),
                new("phoneNumber", "Phone number", "text", false, MaxLength: 30),
                new("email", "Email", "email", false, MaxLength: 180)
            ]),
        new(
            "workflow",
            "Workflow",
            "Configure operational workflow metadata.",
            [
                new("title", "Title", "text", true, MinLength: 2, MaxLength: 120),
                new("category", "Category", "select", true, ["Maintenance", "Sales", "Training", "Support"]),
                new("description", "Description", "textarea", false, MaxLength: 1000)
            ])
    ];

    public static DynamicFormDefinitionDto? Find(string key)
    {
        return Forms.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
    }
}
