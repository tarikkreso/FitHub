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
            throw new HubException("Nemate pristup ovom razgovoru.");

        await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(chatId));
    }

    public async Task LeaveChat(int chatId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, GroupName(chatId));
    }

    public async Task SendMessage(int chatId, string content)
    {
        var message = await sender.Send(new SendChatMessageCommand { ChatId = chatId, Content = content });
        await Clients.Group(GroupName(chatId)).SendAsync("MessageReceived", message);
    }

    public async Task MarkRead(int chatId)
    {
        var count = await sender.Send(new MarkChatMessagesReadCommand { ChatId = chatId });
        await Clients.Group(GroupName(chatId)).SendAsync("MessagesRead", new { chatId, count });
    }

    private static string GroupName(int chatId) => $"chat-{chatId}";
}
