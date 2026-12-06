using FitHub.Domain.Entities.Communication;

namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Preferences;

public sealed class UpdateMyNotificationPreferencesCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<UpdateMyNotificationPreferencesCommand>
{
    public async Task Handle(UpdateMyNotificationPreferencesCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var preferences = await ctx.NotificationPreferences.FirstOrDefaultAsync(x => x.UserID == userId, ct);
        if (preferences is null)
        {
            preferences = new NotificationPreferences { UserID = userId };
            ctx.NotificationPreferences.Add(preferences);
        }

        preferences.MutedCategories = string.Join(',', request.MutedCategories.Distinct());
        preferences.MinPriority = request.MinPriority;
        preferences.HighlightHighPriority = request.HighlightHighPriority;

        await ctx.SaveChangesAsync(ct);
    }
}
