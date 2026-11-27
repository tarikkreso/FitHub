namespace FitHub.Application.Modules.Workout.Workouts.Commands.Delete;

public sealed class DeleteWorkoutCommandValidator : AbstractValidator<DeleteWorkoutCommand>
{
    public DeleteWorkoutCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
