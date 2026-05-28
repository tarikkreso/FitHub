namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/dynamic-forms")]
[Authorize(Roles = "Admin")]
public sealed class DynamicFormsController : ControllerBase
{
    private static readonly DynamicFormDefinitionDto[] Forms =
    [
        new(
            "user-registration",
            "User Registration",
            "Full intake form for a new fitness center member.",
            [
                new("firstName", "First Name", "text", true, null, null, 2, 80),
                new("lastName", "Last Name", "text", true, null, null, 2, 80),
                new("email", "Email Address", "email", true, null, null, 5, 120),
                new("city", "City", "autocomplete", false, ["Sarajevo", "Mostar", "Tuzla", "Zenica", "Banja Luka", "Bihac", "Travnik", "Brcko", "Livno", "Gorazde"], null, null, 80),
                new("subscriptionPlan", "Subscription Plan", "select", true, ["Basic Plan - 60 BAM", "Premium Plan - 120 BAM", "VIP Plan - 200 BAM"], ["basic", "premium", "vip"], null, null),
                new("notes", "Notes", "textarea", false, null, null, null, 400)
            ]),
        new(
            "lead-capture",
            "Lead Capture",
            "Short lead form for interested prospects.",
            [
                new("firstName", "First Name", "text", true, null, null, 2, 80),
                new("lastName", "Last Name", "text", true, null, null, 2, 80),
                new("email", "Email Address", "email", true, null, null, 5, 120),
                new("city", "City", "autocomplete", false, ["Sarajevo", "Mostar", "Tuzla", "Zenica", "Banja Luka", "Bihac", "Travnik", "Brcko", "Livno", "Gorazde"], null, null, 80),
                new("interest", "Area of Interest", "select", true, ["Personal training", "Group classes", "Nutrition coaching"], ["personal-training", "group-classes", "nutrition"], null, null),
                new("notes", "Notes", "textarea", false, null, null, null, 400)
            ])
    ];

    [HttpGet]
    public ActionResult<IReadOnlyList<DynamicFormSummaryDto>> List()
    {
        return Ok(Forms.Select(x => new DynamicFormSummaryDto(x.Key, x.Title, x.Description)).ToList());
    }

    [HttpGet("{key}")]
    public ActionResult<DynamicFormDefinitionDto> Get(string key)
    {
        var form = Forms.FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.OrdinalIgnoreCase));
        return form is null ? NotFound("Dynamic form definition was not found.") : Ok(form);
    }
}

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
    IReadOnlyList<string>? Options,
    IReadOnlyList<string>? OptionValues,
    int? MinLength,
    int? MaxLength);
