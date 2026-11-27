namespace FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;

public sealed class CreateFitnessPlanCommandValidator : AbstractValidator<CreateFitnessPlanCommand>
{
    public static readonly string[] Difficulties = ["Beginner", "Intermediate", "Advanced"];

    public CreateFitnessPlanCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
        RuleFor(x => x.Difficulty)
            .Must(d => Difficulties.Contains(d))
            .WithMessage("Difficulty must be Beginner, Intermediate or Advanced.")
            .When(x => !string.IsNullOrWhiteSpace(x.Difficulty));
        RuleFor(x => x.Price).InclusiveBetween(0, 10000);
        RuleFor(x => x.DailyDurationInMinutes).InclusiveBetween(5, 300).When(x => x.DailyDurationInMinutes.HasValue);
        RuleFor(x => x.DurationInWeeks).InclusiveBetween(1, 52).When(x => x.DurationInWeeks.HasValue);
        RuleFor(x => x.CenterID).GreaterThan(0).When(x => x.CenterID.HasValue);
        RuleFor(x => x.FitnessPlanTypeID).GreaterThan(0);
    }
}
