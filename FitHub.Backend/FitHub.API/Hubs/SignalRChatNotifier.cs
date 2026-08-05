using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Communication.Messages.Queries.List;
using Microsoft.AspNetCore.SignalR;

namespace FitHub.API.Hubs;

/// <summary>
/// SignalR-backed <see cref="IChatNotifier"/>. Uses <see cref="IHubContext{THub}"/> so the
/// broadcast works from any entry point, including plain REST requests that never touch the hub.
/// </summary>
public sealed class SignalRChatNotifier(IHubContext<ChatHub> hubContext) : IChatNotifier
{
    public Task MessageReceivedAsync(int chatId, MessageDto message, CancellationToken ct = default) =>
        hubContext.Clients.Group(ChatHub.GroupName(chatId)).SendAsync("MessageReceived", message, ct);

    public Task MessagesReadAsync(int chatId, int count, CancellationToken ct = default) =>
        hubContext.Clients.Group(ChatHub.GroupName(chatId)).SendAsync("MessagesRead", new { chatId, count }, ct);
}
