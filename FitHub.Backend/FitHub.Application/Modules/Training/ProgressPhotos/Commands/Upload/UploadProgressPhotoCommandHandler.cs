using FitHub.Application.Modules.Admin.MediaAssets.Services;
using ProgressPhotoEntity = FitHub.Domain.Entities.Training.ProgressPhotos;

namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Upload;

public sealed class UploadProgressPhotoCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IMediaAssetStorage storage,
    TimeProvider clock)
    : IRequestHandler<UploadProgressPhotoCommand, int>
{
    public async Task<int> Handle(UploadProgressPhotoCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var asset = await storage.UploadAsync(
            request.Content, request.FileName, request.ContentType, request.SizeBytes, "Progress", ct);

        var photo = new ProgressPhotoEntity
        {
            UserID = userId,
            StorageKey = asset.Id,
            TakenAt = request.TakenAt.Date,
            Pose = request.Pose,
            WeightKg = request.WeightKg,
            Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim(),
            UploadedAtUtc = clock.GetUtcNow().UtcDateTime,
            IsDeleted = false
        };

        ctx.ProgressPhotos.Add(photo);
        await ctx.SaveChangesAsync(ct);

        return photo.ProgressPhotoID;
    }
}
