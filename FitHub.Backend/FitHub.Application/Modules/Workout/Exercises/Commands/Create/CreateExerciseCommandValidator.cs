namespace FitHub.Application.Modules.Workout.Exercises.Commands.Create;

public sealed class CreateExerciseCommandValidator : AbstractValidator<CreateExerciseCommand>
{
    public CreateExerciseCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(2000);

        RuleFor(x => x.ImageURL)
            .MaximumLength(500)
            .Must(BeAbsoluteHttpUrl).WithMessage("Image URL must be a valid absolute URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.ImageURL));

        RuleFor(x => x.VideoURL)
            .MaximumLength(500)
            .Must(BeAbsoluteHttpUrl).WithMessage("Video URL must be a valid absolute URL.")
            .When(x => !string.IsNullOrWhiteSpace(x.VideoURL));

        RuleFor(x => x.CenterID).GreaterThan(0).When(x => x.CenterID.HasValue);
    }

    internal static bool BeAbsoluteHttpUrl(string? value)
        => Uri.TryCreate(value?.Trim(), UriKind.Absolute, out var uri)
           && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
}
