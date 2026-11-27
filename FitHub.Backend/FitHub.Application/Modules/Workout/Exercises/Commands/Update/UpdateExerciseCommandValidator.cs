using FitHub.Application.Modules.Workout.Exercises.Commands.Create;

namespace FitHub.Application.Modules.Workout.Exercises.Commands.Update;

public sealed class UpdateExerciseCommandValidator : AbstractValidator<UpdateExerciseCommand>
{
    public UpdateExerciseCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);

        RuleFor(x => x.ImageURL)
            .MaximumLength(500)
            .Must(CreateExerciseCommandValidator.BeAbsoluteHttpUrl)
            .WithMessage("Image URL must be a valid absolute URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageURL));

        RuleFor(x => x.VideoURL)
            .MaximumLength(500)
            .Must(CreateExerciseCommandValidator.BeAbsoluteHttpUrl)
            .WithMessage("Video URL must be a valid absolute URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.VideoURL));
    }
}
