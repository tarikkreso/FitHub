namespace FitHub.Application.Modules.Workout.Workouts.Queries.GetById;

public sealed class GetWorkoutByIdQueryDto
{
    public int WorkoutID { get; init; }
    public string Name { get; init; } = string.Empty;
    public int DurationInMinutes { get; init; }
    public string? Description { get; init; }
    public float? Difficulty { get; init; }
    public int? NumberOfRepetitions { get; init; }
    public int? NumberOfSeries { get; init; }
    public DateTime? UpdatedAtUtc { get; init; }
    public int CenterID { get; init; }
    public string? CenterName { get; init; }
    public int UserID { get; init; }
    public string? TrainerName { get; init; }
}
