namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkRead;

public sealed class MarkMyNotificationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<MarkMyNotificationCommand>
{
    public async Task Handle(MarkMyNotificationCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var item = await ctx.UserNotifications
            .FirstOrDefaultAsync(x => x.UserNotificationID == request.Id && x.UserID == userId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Notification (ID={request.Id}) doesn't exist.");

        item.IsRead = request.IsRead;
        item.ReadAtUtc = request.IsRead ? clock.GetUtcNow().UtcDateTime : null;

        await ctx.SaveChangesAsync(ct);
    }
}
