using FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Commands.Update;

public sealed class UpdateFitnessPlanCommandValidator : AbstractValidator<UpdateFitnessPlanCommand>
{
    public UpdateFitnessPlanCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(4000);
        RuleFor(x => x.Difficulty)
            .Must(d => CreateFitnessPlanCommandValidator.Difficulties.Contains(d))
            .WithMessage("Difficulty must be Beginner, Intermediate or Advanced.")
            .When(x => !string.IsNullOrWhiteSpace(x.Difficulty));
        RuleFor(x => x.Price).InclusiveBetween(0, 10000);
        RuleFor(x => x.DailyDurationInMinutes).InclusiveBetween(5, 300).When(x => x.DailyDurationInMinutes.HasValue);
        RuleFor(x => x.DurationInWeeks).InclusiveBetween(1, 52).When(x => x.DurationInWeeks.HasValue);
        RuleFor(x => x.FitnessPlanTypeID).GreaterThan(0);
    }
}
