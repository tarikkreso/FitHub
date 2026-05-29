using FitHub.Application.Modules.Admin.MediaAssets.Models;

namespace FitHub.Application.Modules.Admin.MediaAssets.Services;

public interface IMediaAssetStorage
{
    Task<IReadOnlyList<MediaAssetDto>> ListAsync(CancellationToken ct);
    Task<MediaAssetDto> UploadAsync(Stream content, string fileName, string contentType, long sizeBytes, string? category, CancellationToken ct);
    Task<MediaAssetContentDto> OpenReadAsync(string id, CancellationToken ct);
    Task DeleteAsync(string id, CancellationToken ct);
}
