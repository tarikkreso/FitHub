using FitHub.Application.Modules.Communication.Messages.Queries.List;

namespace FitHub.Application.Modules.Communication.Messages.Commands.Send;

public sealed class SendChatMessageCommand : IRequest<MessageDto>
{
    public int ChatId { get; init; }
    public string Content { get; init; } = string.Empty;
}
