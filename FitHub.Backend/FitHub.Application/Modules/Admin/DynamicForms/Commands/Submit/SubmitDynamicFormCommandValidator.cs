namespace FitHub.Application.Modules.Admin.DynamicForms.Commands.Submit;

public sealed class SubmitDynamicFormCommandValidator : AbstractValidator<SubmitDynamicFormCommand>
{
    public SubmitDynamicFormCommandValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(80);
        RuleFor(x => x.Values).NotNull();
    }
}
