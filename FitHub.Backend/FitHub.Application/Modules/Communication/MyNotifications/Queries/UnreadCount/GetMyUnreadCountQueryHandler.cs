namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.UnreadCount;

public sealed class GetMyUnreadCountQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyUnreadCountQuery, GetMyUnreadCountQueryDto>
{
    public async Task<GetMyUnreadCountQueryDto> Handle(GetMyUnreadCountQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        var rules = await MyNotificationRules.LoadAsync(ctx, userId, ct);

        var unread = rules.Apply(ctx.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsRead && !x.IsDeleted && !x.Notification!.IsDeleted));

        return new GetMyUnreadCountQueryDto
        {
            Total = await unread.CountAsync(ct),
            High = await unread.CountAsync(x => x.Notification!.Priority == "High", ct)
        };
    }
}
