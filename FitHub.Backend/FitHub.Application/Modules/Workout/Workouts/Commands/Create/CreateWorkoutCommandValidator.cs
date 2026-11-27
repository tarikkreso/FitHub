namespace FitHub.Application.Modules.Workout.Workouts.Commands.Create;

public sealed class CreateWorkoutCommandValidator : AbstractValidator<CreateWorkoutCommand>
{
    public CreateWorkoutCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.DurationInMinutes).InclusiveBetween(1, 600);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Difficulty).InclusiveBetween(1, 5).When(x => x.Difficulty.HasValue);
        RuleFor(x => x.NumberOfRepetitions).InclusiveBetween(1, 1000).When(x => x.NumberOfRepetitions.HasValue);
        RuleFor(x => x.NumberOfSeries).InclusiveBetween(1, 100).When(x => x.NumberOfSeries.HasValue);
        RuleFor(x => x.CenterID).GreaterThan(0).When(x => x.CenterID.HasValue);
    }
}
