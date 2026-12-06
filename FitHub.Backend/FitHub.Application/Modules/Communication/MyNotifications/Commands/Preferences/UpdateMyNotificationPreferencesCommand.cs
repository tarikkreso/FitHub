namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Preferences;

public sealed class UpdateMyNotificationPreferencesCommand : IRequest
{
    public string[] MutedCategories { get; init; } = [];
    public string MinPriority { get; init; } = "Low";
    public bool HighlightHighPriority { get; init; } = true;
}
