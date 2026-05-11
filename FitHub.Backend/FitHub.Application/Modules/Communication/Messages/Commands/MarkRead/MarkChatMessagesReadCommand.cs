namespace FitHub.Application.Modules.Communication.Messages.Commands.MarkRead;

public sealed class MarkChatMessagesReadCommand : IRequest<int>
{
    public int ChatId { get; init; }
}
