namespace FitHub.Application.Modules.Workout.Exercises.Commands.Create;

public sealed class CreateExerciseCommand : IRequest<int>
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ImageURL { get; init; }
    public string? VideoURL { get; init; }

    /// <summary>Optional; falls back to the current user's center.</summary>
    public int? CenterID { get; init; }
}
