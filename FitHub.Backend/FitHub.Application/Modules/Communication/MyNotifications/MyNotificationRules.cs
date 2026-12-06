using FitHub.Domain.Entities.Communication;
using FitHub.Shared.Constants;

namespace FitHub.Application.Modules.Communication.MyNotifications;

public sealed class MyNotificationRules
{
    public string[] MutedCategories { get; init; } = [];
    public string MinPriority { get; init; } = "Low";
    public bool HighlightHighPriority { get; init; } = true;

    public string[] AllowedPriorities =>
        NotificationValues.Priorities.Skip(Array.IndexOf(NotificationValues.Priorities, MinPriority)).ToArray();

    public static async Task<MyNotificationRules> LoadAsync(IAppDbContext ctx, int userId, CancellationToken ct)
    {
        var preferences = await ctx.NotificationPreferences
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.UserID == userId, ct);

        return preferences is null ? new MyNotificationRules() : FromEntity(preferences);
    }

    public static MyNotificationRules FromEntity(NotificationPreferences preferences) => new()
    {
        MutedCategories = preferences.MutedCategories.Split(',', StringSplitOptions.RemoveEmptyEntries),
        MinPriority = preferences.MinPriority,
        HighlightHighPriority = preferences.HighlightHighPriority
    };

    public IQueryable<UserNotifications> Apply(IQueryable<UserNotifications> query)
    {
        var muted = MutedCategories;
        var allowed = AllowedPriorities;
        return query.Where(x => !muted.Contains(x.Notification!.Category) && allowed.Contains(x.Notification!.Priority));
    }
}
