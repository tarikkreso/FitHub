namespace FitHub.Application.Modules.Workout.Workouts.Commands.Delete;

public sealed class DeleteWorkoutCommand : IRequest
{
    public int Id { get; init; }
}
