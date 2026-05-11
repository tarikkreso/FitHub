namespace FitHub.Application.Modules.Communication.Messages.Queries.List;

public sealed class MessageDto
{
    public int MessageId { get; init; }
    public int ChatId { get; init; }
    public int SenderUserId { get; init; }
    public string Content { get; init; } = string.Empty;
    public DateTime SentAt { get; init; }
    public string Status { get; init; } = string.Empty;
}
