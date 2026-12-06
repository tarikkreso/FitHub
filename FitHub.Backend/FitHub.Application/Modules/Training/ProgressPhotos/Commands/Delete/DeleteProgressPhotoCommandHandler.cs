namespace FitHub.Application.Modules.Training.ProgressPhotos.Commands.Delete;

public sealed class DeleteProgressPhotoCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteProgressPhotoCommand>
{
    public async Task Handle(DeleteProgressPhotoCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var photo = await ctx.ProgressPhotos
            .FirstOrDefaultAsync(x => x.ProgressPhotoID == request.Id && x.UserID == userId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Photo (ID={request.Id}) doesn't exist.");

        photo.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);
    }
}
