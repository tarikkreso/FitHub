namespace FitHub.Application.Modules.Workout.Exercises.Commands.Update;

public sealed class UpdateExerciseCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ImageURL { get; init; }
    public string? VideoURL { get; init; }
}
