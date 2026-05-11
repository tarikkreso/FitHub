namespace FitHub.Application.Modules.Communication.Chats.Queries.Access;

public sealed class CanAccessChatQuery : IRequest<bool>
{
    public int ChatId { get; init; }
}
