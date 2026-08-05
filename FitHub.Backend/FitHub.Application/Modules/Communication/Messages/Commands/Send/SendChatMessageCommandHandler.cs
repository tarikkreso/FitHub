using FitHub.Application.Modules.Communication.Messages.Queries.List;
using FitHub.Domain.Entities.Communication;

namespace FitHub.Application.Modules.Communication.Messages.Commands.Send;

public sealed class SendChatMessageCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IChatNotifier notifier)
    : IRequestHandler<SendChatMessageCommand, MessageDto>
{
    public async Task<MessageDto> Handle(SendChatMessageCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var userId = currentUser.UserId.Value;
        var isAdmin = currentUser.RoleId == 3;
        var canAccess = isAdmin || await ctx.ChatsUsers.AnyAsync(x => x.ChatID == request.ChatId && x.UserID == userId && !x.IsDeleted, ct);
        if (!canAccess)
            throw new MarketUnauthorizedException("You do not have access to this chat.");

        var chat = await ctx.Chats.FirstOrDefaultAsync(x => x.ChatID == request.ChatId && !x.IsDeleted && x.IsActive, ct);
        if (chat is null)
            throw new MarketNotFoundException($"Chat with ID {request.ChatId} was not found.");

        var user = await ctx.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted, ct);
        if (user is null)
            throw new MarketUnauthorizedException("User was not found.");

        var message = new FitHub.Domain.Entities.Communication.Messages
        {
            MessageID = 0,
            ChatID = request.ChatId,
            Chat = chat,
            UserSenderID = userId,
            User = user,
            Content = request.Content.Trim(),
            SentAt = DateTime.UtcNow,
            Status = "Sent",
            IsDeleted = false
        };

        ctx.Messages.Add(message);
        await ctx.SaveChangesAsync(ct);

        var dto = new MessageDto
        {
            MessageId = message.MessageID,
            ChatId = message.ChatID,
            SenderUserId = message.UserSenderID,
            Content = message.Content,
            SentAt = message.SentAt,
            Status = message.Status
        };

        // Broadcast here so the hub and the REST fallback behave identically.
        await notifier.MessageReceivedAsync(message.ChatID, dto, ct);

        return dto;
    }
}
