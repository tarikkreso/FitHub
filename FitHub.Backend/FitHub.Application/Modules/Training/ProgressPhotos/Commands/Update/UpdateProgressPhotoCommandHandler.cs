namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Update;

public sealed class UpdateProgressPhotoCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateProgressPhotoCommand>
{
    public async Task Handle(UpdateProgressPhotoCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var photo = await ctx.ProgressPhotos
            .FirstOrDefaultAsync(x => x.ProgressPhotoID == request.Id && x.UserID == userId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Photo (ID={request.Id}) doesn't exist.");

        photo.TakenAt = request.TakenAt.Date;
        photo.Pose = request.Pose;
        photo.WeightKg = request.WeightKg;
        photo.Note = string.IsNullOrWhiteSpace(request.Note) ? null : request.Note.Trim();

        await ctx.SaveChangesAsync(ct);
    }
}
