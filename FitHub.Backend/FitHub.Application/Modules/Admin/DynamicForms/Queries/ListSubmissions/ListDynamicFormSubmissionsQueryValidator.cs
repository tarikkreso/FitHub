namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.ListSubmissions;

public sealed class ListDynamicFormSubmissionsQueryValidator : AbstractValidator<ListDynamicFormSubmissionsQuery>
{
    public ListDynamicFormSubmissionsQueryValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(80);
    }
}
