namespace FitHub.Application.Modules.Admin.Workflows.Commands.Delete;

public sealed class DeleteWorkflowCommandValidator : AbstractValidator<DeleteWorkflowCommand>
{
    public DeleteWorkflowCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
