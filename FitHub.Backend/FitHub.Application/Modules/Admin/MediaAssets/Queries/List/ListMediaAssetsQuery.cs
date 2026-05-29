using FitHub.Application.Modules.Admin.MediaAssets.Models;

namespace FitHub.Application.Modules.Admin.MediaAssets.Queries.List;

public sealed record ListMediaAssetsQuery : IRequest<IReadOnlyList<MediaAssetDto>>;
