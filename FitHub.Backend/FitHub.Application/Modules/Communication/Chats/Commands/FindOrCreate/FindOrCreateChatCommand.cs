using FitHub.Application.Modules.Communication.Chats.Queries.List;

namespace FitHub.Application.Modules.Communication.Chats.Commands.FindOrCreate;

public sealed class FindOrCreateChatCommand : IRequest<ChatListItemDto>
{
    public int ParticipantUserId { get; init; }
}
