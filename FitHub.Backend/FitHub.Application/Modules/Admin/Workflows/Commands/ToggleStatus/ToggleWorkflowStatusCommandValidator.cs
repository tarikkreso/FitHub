namespace FitHub.Application.Modules.Admin.Workflows.Commands.ToggleStatus;

public sealed class ToggleWorkflowStatusCommandValidator : AbstractValidator<ToggleWorkflowStatusCommand>
{
    public ToggleWorkflowStatusCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
