namespace FitHub.Application.Modules.Workout.Workouts.Commands.Update;

public sealed class UpdateWorkoutCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public int DurationInMinutes { get; init; }
    public string? Description { get; init; }
    public float? Difficulty { get; init; }
    public int? NumberOfRepetitions { get; init; }
    public int? NumberOfSeries { get; init; }
}
