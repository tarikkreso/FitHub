namespace FitHub.Application.Modules.Workout.Workouts.Commands.Create;

public sealed class CreateWorkoutCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
    public int DurationInMinutes { get; init; }
    public string? Description { get; init; }
    public float? Difficulty { get; init; }
    public int? NumberOfRepetitions { get; init; }
    public int? NumberOfSeries { get; init; }
    public int? CenterID { get; init; }
}
