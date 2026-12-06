namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Update;

public sealed class UpdateProgressPhotoCommandValidator : AbstractValidator<UpdateProgressPhotoCommand>
{
    public UpdateProgressPhotoCommandValidator(TimeProvider clock)
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.TakenAt).LessThanOrEqualTo(_ => clock.GetUtcNow().UtcDateTime.AddDays(1))
            .WithMessage("The photo date cannot be in the future.");
        RuleFor(x => x.Pose).Must(p => ProgressPhotoPoses.All.Contains(p))
            .WithMessage("Pose must be Front, Side, Back or Other.");
        RuleFor(x => x.WeightKg).InclusiveBetween(20, 400).When(x => x.WeightKg.HasValue);
        RuleFor(x => x.Note).MaximumLength(500);
    }
}
