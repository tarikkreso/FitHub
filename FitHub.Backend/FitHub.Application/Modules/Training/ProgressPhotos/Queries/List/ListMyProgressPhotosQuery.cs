namespace FitHub.Application.Modules.Training.ProgressPhotos.Queries.List;

public sealed class ListMyProgressPhotosQuery : BasePagedQuery<ProgressPhotoDto>
{
    public string? Pose { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string? Search { get; init; }
    public bool OldestFirst { get; init; }
}

public sealed class ProgressPhotoDto
{
    public int ProgressPhotoID { get; init; }
    public DateTime TakenAt { get; init; }
    public string Pose { get; init; } = string.Empty;
    public decimal? WeightKg { get; init; }
    public string? Note { get; init; }
}
