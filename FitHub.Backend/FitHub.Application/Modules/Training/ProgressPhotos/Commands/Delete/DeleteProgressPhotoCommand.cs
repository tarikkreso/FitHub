namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Delete;

public sealed class DeleteProgressPhotoCommand : IRequest
{
    public int Id { get; init; }
}
