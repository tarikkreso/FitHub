namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkAllRead;

public sealed class MarkAllMyNotificationsReadCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<MarkAllMyNotificationsReadCommand, int>
{
    public async Task<int> Handle(MarkAllMyNotificationsReadCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        var now = clock.GetUtcNow().UtcDateTime;

        var unread = await ctx.UserNotifications
            .Where(x => x.UserID == userId && !x.IsRead && !x.IsDeleted)
            .ToListAsync(ct);

        foreach (var item in unread)
        {
            item.IsRead = true;
            item.ReadAtUtc = now;
        }

        await ctx.SaveChangesAsync(ct);
        return unread.Count;
    }
}
