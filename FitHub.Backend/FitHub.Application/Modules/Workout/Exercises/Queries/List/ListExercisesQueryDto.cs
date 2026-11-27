namespace FitHub.Application.Modules.Workout.Exercises.Queries.List;

public sealed class ListExercisesQueryDto
{
    public int ExerciseID { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string? ImageURL { get; init; }
    public string? VideoURL { get; init; }
    public int CenterID { get; init; }
    public string? CenterName { get; init; }
    public int UserID { get; init; }
    public string? TrainerName { get; init; }
}
