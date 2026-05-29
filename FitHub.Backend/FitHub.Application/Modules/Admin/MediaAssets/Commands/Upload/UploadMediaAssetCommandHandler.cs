using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;

namespace FitHub.Application.Modules.Admin.MediaAssets.Commands.Upload;

public sealed class UploadMediaAssetCommandHandler(IMediaAssetStorage storage)
    : IRequestHandler<UploadMediaAssetCommand, MediaAssetDto>
{
    public Task<MediaAssetDto> Handle(UploadMediaAssetCommand request, CancellationToken ct)
    {
        return storage.UploadAsync(request.Content, request.FileName, request.ContentType, request.SizeBytes, request.Category, ct);
    }
}
