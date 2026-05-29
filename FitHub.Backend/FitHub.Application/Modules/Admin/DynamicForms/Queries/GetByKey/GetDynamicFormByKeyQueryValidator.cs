namespace FitHub.Application.Modules.Admin.DynamicForms.Queries.GetByKey;

public sealed class GetDynamicFormByKeyQueryValidator : AbstractValidator<GetDynamicFormByKeyQuery>
{
    public GetDynamicFormByKeyQueryValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(80);
    }
}
