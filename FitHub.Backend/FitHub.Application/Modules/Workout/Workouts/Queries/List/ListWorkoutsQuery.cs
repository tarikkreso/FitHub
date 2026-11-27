namespace FitHub.Application.Modules.Workout.Workouts.Queries.List;

public sealed class ListWorkoutsQuery : BasePagedQuery<ListWorkoutsQueryDto>
{
    public string? Search { get; init; }
    public int? CenterID { get; init; }
    public int? UserID { get; init; }
    public int? MinDuration { get; init; }
    public int? MaxDuration { get; init; }
    public float? MinDifficulty { get; init; }
    public float? MaxDifficulty { get; init; }
}
