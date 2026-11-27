namespace FitHub.Application.Modules.Workout.Exercises.Commands.Delete;

public sealed class DeleteExerciseCommand : IRequest
{
    public int Id { get; init; }
}
