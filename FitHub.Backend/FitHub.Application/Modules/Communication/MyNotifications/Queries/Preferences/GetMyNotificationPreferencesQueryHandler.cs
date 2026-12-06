namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.Preferences;

public sealed class GetMyNotificationPreferencesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetMyNotificationPreferencesQuery, MyNotificationRules>
{
    public async Task<MyNotificationRules> Handle(GetMyNotificationPreferencesQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        return await MyNotificationRules.LoadAsync(ctx, userId, ct);
    }
}
