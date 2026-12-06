namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Upload;

public sealed class UploadProgressPhotoCommandValidator : AbstractValidator<UploadProgressPhotoCommand>
{
    public UploadProgressPhotoCommandValidator(TimeProvider clock)
    {
        RuleFor(x => x.ContentType).Must(t => ProgressPhotoPoses.ImageTypes.Contains(t))
            .WithMessage("Only JPG, PNG and WEBP images are allowed.");
        RuleFor(x => x.SizeBytes).GreaterThan(0).LessThanOrEqualTo(ProgressPhotoPoses.MaxBytes)
            .WithMessage("The image must be smaller than 10 MB.");
        RuleFor(x => x.TakenAt).LessThanOrEqualTo(_ => clock.GetUtcNow().UtcDateTime.AddDays(1))
            .WithMessage("The photo date cannot be in the future.");
        RuleFor(x => x.Pose).Must(p => ProgressPhotoPoses.All.Contains(p))
            .WithMessage("Pose must be Front, Side, Back or Other.");
        RuleFor(x => x.WeightKg).InclusiveBetween(20, 400).When(x => x.WeightKg.HasValue);
        RuleFor(x => x.Note).MaximumLength(500);
    }
}
