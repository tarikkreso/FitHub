namespace FitHub.Application.Modules.Admin.Workflows.Queries.List;

public sealed class WorkflowDto
{
    public int Id { get; init; }
    public required string Key { get; init; }
    public required string Title { get; init; }
    public required string Subtitle { get; init; }
    public required string Description { get; init; }
    public required string Icon { get; init; }
    public bool IsActive { get; init; }
    public string? TriggerKey { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
