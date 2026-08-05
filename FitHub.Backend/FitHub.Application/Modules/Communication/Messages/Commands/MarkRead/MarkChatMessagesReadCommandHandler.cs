namespace FitHub.Application.Modules.Communication.Messages.Commands.MarkRead;

public sealed class MarkChatMessagesReadCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IChatNotifier notifier)
    : IRequestHandler<MarkChatMessagesReadCommand, int>
{
    public async Task<int> Handle(MarkChatMessagesReadCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var userId = currentUser.UserId.Value;
        var isAdmin = currentUser.RoleId == 3;
        var canAccess = isAdmin || await ctx.ChatsUsers.AnyAsync(x => x.ChatID == request.ChatId && x.UserID == userId && !x.IsDeleted, ct);
        if (!canAccess)
            throw new MarketUnauthorizedException("You do not have access to this chat.");

        var messages = await ctx.Messages
            .Where(x => x.ChatID == request.ChatId && !x.IsDeleted && x.UserSenderID != userId && x.Status != "Read")
            .ToListAsync(ct);

        foreach (var message in messages)
            message.Status = "Read";

        await ctx.SaveChangesAsync(ct);

        // Broadcast here so the hub and the REST fallback behave identically.
        await notifier.MessagesReadAsync(request.ChatId, messages.Count, ct);

        return messages.Count;
    }
}
