namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.List;

public sealed class ListMyNotificationsQueryDto
{
    public int UserNotificationID { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Priority { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public string? SenderName { get; init; }
    public bool IsRead { get; init; }
    public bool IsHighlighted { get; init; }
}
