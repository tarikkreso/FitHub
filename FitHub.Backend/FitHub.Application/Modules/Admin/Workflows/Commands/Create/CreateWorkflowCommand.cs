namespace FitHub.Application.Modules.Admin.Workflows.Commands.Create;

public sealed class CreateWorkflowCommand : IRequest<int>
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public string Icon { get; init; } = "schema";
    public bool IsActive { get; init; }

    /// <summary>Optional system process this workflow runs.</summary>
    public string? TriggerKey { get; init; }
}
