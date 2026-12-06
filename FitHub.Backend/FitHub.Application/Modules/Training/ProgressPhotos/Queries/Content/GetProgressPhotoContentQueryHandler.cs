using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;

namespace FitHub.Application.Modules.Training.ProgressPhotos.Queries.Content;

public sealed class GetProgressPhotoContentQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, IMediaAssetStorage storage)
    : IRequestHandler<GetProgressPhotoContentQuery, MediaAssetContentDto>
{
    public async Task<MediaAssetContentDto> Handle(GetProgressPhotoContentQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var storageKey = await ctx.ProgressPhotos
            .AsNoTracking()
            .Where(x => x.ProgressPhotoID == request.Id && x.UserID == userId && !x.IsDeleted)
            .Select(x => x.StorageKey)
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Photo (ID={request.Id}) doesn't exist.");

        return await storage.OpenReadAsync(storageKey, ct);
    }
}
