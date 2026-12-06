namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Upload;

public sealed class UploadProgressPhotoCommand : IRequest<int>
{
    public required Stream Content { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public DateTime TakenAt { get; init; }
    public string Pose { get; init; } = "Front";
    public decimal? WeightKg { get; init; }
    public string? Note { get; init; }
}
