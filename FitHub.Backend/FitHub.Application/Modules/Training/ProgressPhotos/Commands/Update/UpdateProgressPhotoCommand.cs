namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Update;

public sealed class UpdateProgressPhotoCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public DateTime TakenAt { get; init; }
    public string Pose { get; init; } = "Front";
    public decimal? WeightKg { get; init; }
    public string? Note { get; init; }
}
