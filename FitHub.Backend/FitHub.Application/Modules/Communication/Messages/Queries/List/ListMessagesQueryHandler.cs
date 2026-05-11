namespace FitHub.Application.Modules.Communication.Messages.Queries.List;

public sealed class ListMessagesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMessagesQuery, IReadOnlyList<MessageDto>>
{
    public async Task<IReadOnlyList<MessageDto>> Handle(ListMessagesQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedAccessException("Niste prijavljeni.");

        var userId = currentUser.UserId.Value;
        var isAdmin = currentUser.RoleId == 3;
        var canAccess = isAdmin || await ctx.ChatsUsers.AnyAsync(x => x.ChatID == request.ChatId && x.UserID == userId && !x.IsDeleted, ct);
        if (!canAccess)
            throw new UnauthorizedAccessException("Nemate pristup ovom razgovoru.");

        return await ctx.Messages
            .AsNoTracking()
            .Where(x => x.ChatID == request.ChatId && !x.IsDeleted)
            .OrderBy(x => x.SentAt)
            .Select(x => new MessageDto
            {
                MessageId = x.MessageID,
                ChatId = x.ChatID,
                SenderUserId = x.UserSenderID,
                Content = x.Content,
                SentAt = x.SentAt,
                Status = x.Status
            })
            .ToListAsync(ct);
    }
}
