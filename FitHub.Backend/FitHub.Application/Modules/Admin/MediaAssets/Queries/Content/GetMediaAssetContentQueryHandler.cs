using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;

namespace FitHub.Application.Modules.Admin.MediaAssets.Queries.Content;

public sealed class GetMediaAssetContentQueryHandler(IMediaAssetStorage storage)
    : IRequestHandler<GetMediaAssetContentQuery, MediaAssetContentDto>
{
    public Task<MediaAssetContentDto> Handle(GetMediaAssetContentQuery request, CancellationToken ct)
    {
        return storage.OpenReadAsync(request.Id, ct);
    }
}
