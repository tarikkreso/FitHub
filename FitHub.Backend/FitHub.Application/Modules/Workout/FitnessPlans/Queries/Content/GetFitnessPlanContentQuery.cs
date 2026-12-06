namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.Content;

public sealed class GetFitnessPlanContentQuery : IRequest<GetFitnessPlanContentQueryDto>
{
    public int PlanId { get; init; }
}

public sealed class GetFitnessPlanContentQueryDto
{
    public bool HasAccess { get; init; }
    public int LockedCount { get; init; }
    public List<PlanSessionDto> Sessions { get; init; } = [];
}

public sealed class PlanSessionDto
{
    public int SessionID { get; init; }
    public int WeekNumber { get; init; }
    public string Title { get; init; } = string.Empty;
    public bool IsPreview { get; init; }
    public bool IsLocked { get; init; }
    public string? Content { get; init; }
}
