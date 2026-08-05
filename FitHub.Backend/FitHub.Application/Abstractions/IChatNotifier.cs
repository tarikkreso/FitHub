using FitHub.Application.Modules.Communication.Messages.Queries.List;

namespace FitHub.Application.Abstractions;

/// <summary>
/// Pushes chat events to connected clients. Implemented over SignalR in the API layer
/// so that message handlers broadcast the same way regardless of whether the request
/// arrived through the hub or through the REST fallback endpoint.
/// </summary>
public interface IChatNotifier
{
    Task MessageReceivedAsync(int chatId, MessageDto message, CancellationToken ct = default);

    Task MessagesReadAsync(int chatId, int count, CancellationToken ct = default);
}
