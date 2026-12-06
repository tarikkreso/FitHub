using FitHub.Application.Modules.Admin.MediaAssets.Models;

namespace FitHub.Application.Modules.Training.ProgressPhotos.Queries.Content;

public sealed class GetProgressPhotoContentQuery : IRequest<MediaAssetContentDto>
{
    public int Id { get; init; }
}
