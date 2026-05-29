using FitHub.Application.Modules.Admin.MediaAssets.Models;

namespace FitHub.Application.Modules.Admin.MediaAssets.Queries.Content;

public sealed record GetMediaAssetContentQuery(string Id) : IRequest<MediaAssetContentDto>;
