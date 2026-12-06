namespace FitHub.Application.Modules.Communication.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQueryDto
{
    public int NotificationID { get; init; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Priority { get; init; } = string.Empty;
    public string Category { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
    public int CenterID { get; init; }
    public string? CenterName { get; init; }
    public int UserSenderID { get; init; }
    public string? SenderName { get; init; }
    public int? TargetUserID { get; init; }
    public int RecipientsCount { get; init; }
    public int ReadCount { get; init; }
}
