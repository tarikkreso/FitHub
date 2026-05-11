namespace FitHub.Application.Modules.Communication.Chats.Queries.List;

public sealed class ChatListItemDto
{
    public int ChatId { get; init; }
    public DateTime StartedAt { get; init; }
    public string ParticipantNames { get; init; } = string.Empty;
    public string? LastMessage { get; init; }
    public DateTime? LastMessageAt { get; init; }
    public int UnreadCount { get; init; }
}
