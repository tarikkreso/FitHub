namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Delete;

public sealed class DeleteProgressPhotoCommandValidator : AbstractValidator<DeleteProgressPhotoCommand>
{
    public DeleteProgressPhotoCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
