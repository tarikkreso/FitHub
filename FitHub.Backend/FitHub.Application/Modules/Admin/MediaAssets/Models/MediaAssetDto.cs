namespace FitHub.Application.Modules.Admin.MediaAssets.Models;

public sealed class MediaAssetDto
{
    public string Id { get; init; } = string.Empty;
    public string FileName { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public long SizeBytes { get; init; }
    public string ContentType { get; init; } = string.Empty;
    public DateTime UploadedAtUtc { get; init; }
    public string? StorageFileName { get; init; }
}
