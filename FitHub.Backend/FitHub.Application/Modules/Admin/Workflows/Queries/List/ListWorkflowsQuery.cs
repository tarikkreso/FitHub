namespace FitHub.Application.Modules.Admin.Workflows.Queries.List;

public sealed class ListWorkflowsQuery : BasePagedQuery<WorkflowDto>
{
    /// <summary>Free-text match over title and description.</summary>
    public string? Search { get; init; }

    /// <summary>Filter by activation state; null returns both.</summary>
    public bool? IsActive { get; init; }
}
