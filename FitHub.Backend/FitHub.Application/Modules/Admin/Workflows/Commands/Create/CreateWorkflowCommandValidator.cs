namespace FitHub.Application.Modules.Admin.Workflows.Commands.Create;

public sealed class CreateWorkflowCommandValidator : AbstractValidator<CreateWorkflowCommand>
{
    public CreateWorkflowCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MinimumLength(2).MaximumLength(120);
        RuleFor(x => x.Subtitle).NotEmpty().MaximumLength(180);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
        RuleFor(x => x.Icon).NotEmpty().MaximumLength(60);
        RuleFor(x => x.TriggerKey).MaximumLength(80);
    }
}
