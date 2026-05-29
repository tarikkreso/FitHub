using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;

namespace FitHub.Application.Modules.Admin.MediaAssets.Queries.List;

public sealed class ListMediaAssetsQueryHandler(IMediaAssetStorage storage)
    : IRequestHandler<ListMediaAssetsQuery, IReadOnlyList<MediaAssetDto>>
{
    public Task<IReadOnlyList<MediaAssetDto>> Handle(ListMediaAssetsQuery request, CancellationToken ct)
    {
        return storage.ListAsync(ct);
    }
}
