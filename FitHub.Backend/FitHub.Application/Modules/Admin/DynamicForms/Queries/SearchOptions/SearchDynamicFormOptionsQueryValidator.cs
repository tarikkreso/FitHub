namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.SearchOptions;

public sealed class SearchDynamicFormOptionsQueryValidator : AbstractValidator<SearchDynamicFormOptionsQuery>
{
    public SearchDynamicFormOptionsQueryValidator()
    {
        RuleFor(x => x.Source).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Search).MaximumLength(80);
    }
}
