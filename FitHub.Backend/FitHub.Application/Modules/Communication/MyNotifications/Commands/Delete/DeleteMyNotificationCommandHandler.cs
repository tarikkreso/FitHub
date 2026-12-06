namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Delete;

public sealed class DeleteMyNotificationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<DeleteMyNotificationCommand>
{
    public async Task Handle(DeleteMyNotificationCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var item = await ctx.UserNotifications
            .FirstOrDefaultAsync(x => x.UserNotificationID == request.Id && x.UserID == userId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Notification (ID={request.Id}) doesn't exist.");

        item.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);
    }
}
