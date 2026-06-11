namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.SearchOptions;

public sealed record SearchDynamicFormOptionsQuery(string Source, string? Search)
    : IRequest<IReadOnlyList<string>>;
