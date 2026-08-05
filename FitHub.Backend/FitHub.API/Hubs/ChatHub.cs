using FitHub.Application.Modules.Communication.Chats.Queries.Access;
using FitHub.Application.Modules.Communication.Messages.Commands.MarkRead;
using FitHub.Application.Modules.Communication.Messages.Commands.Send;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace FitHub.API.Hubs;

[Authorize]
public sealed class ChatHub(ISender sender) : Hub
{
    public async Task JoinChat(int chatId)
    {
        if (!await sender.Send(new CanAccessChatQuery { ChatId = chatId }))
            throw new HubException("You do not have access to this conversation.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(chatId));
    }

    public async Task LeaveChat(int chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(chatId));
    }

    // The handlers broadcast through IChatNotifier, so both this hub and the REST
    // endpoints in MessagesController produce the same events.
    public async Task SendMessage(int chatId, string content)
    {
        await sender.Send(new SendChatMessageCommand { ChatId = chatId, Content = content });
    }

    public async Task MarkRead(int chatId)
    {
        await sender.Send(new MarkChatMessagesReadCommand { ChatId = chatId });
    }

    internal static string GroupName(int chatId) => $"chat-{chatId}";
}
