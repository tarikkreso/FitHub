namespace FitHub.Application.Modules.Communication.Chats.Queries.List;

public sealed class ListChatsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListChatsQuery, IReadOnlyList<ChatListItemDto>>
{
    public async Task<IReadOnlyList<ChatListItemDto>> Handle(ListChatsQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var userId = currentUser.UserId.Value;
        var isAdmin = currentUser.RoleId == 3;

        var chats = await ctx.Chats
            .AsNoTracking()
            .Where(x => !x.IsDeleted && x.IsActive)
            .Where(x => isAdmin || ctx.ChatsUsers.Any(cu => cu.ChatID == x.ChatID && cu.UserID == userId && !cu.IsDeleted))
            .Select(x => new ChatListItemDto
            {
                ChatId = x.ChatID,
                StartedAt = x.StartedAt,
                LastMessage = ctx.Messages
                    .Where(m => m.ChatID == x.ChatID && !m.IsDeleted)
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => m.Content)
                    .FirstOrDefault(),
                LastMessageAt = ctx.Messages
                    .Where(m => m.ChatID == x.ChatID && !m.IsDeleted)
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => (DateTime?)m.SentAt)
                    .FirstOrDefault(),
                UnreadCount = ctx.Messages.Count(m => m.ChatID == x.ChatID && !m.IsDeleted && m.UserSenderID != userId && m.Status != "Read")
            })
            .OrderByDescending(x => x.LastMessageAt ?? x.StartedAt)
            .ToListAsync(ct);

        var chatIds = chats.Select(x => x.ChatId).ToList();
        var participants = await ctx.ChatsUsers
            .AsNoTracking()
            .Where(x => chatIds.Contains(x.ChatID) && !x.IsDeleted)
            .Select(x => new { x.ChatID, Name = x.User.Name + " " + x.User.Surname })
            .ToListAsync(ct);

        return chats.Select(x => new ChatListItemDto
        {
            ChatId = x.ChatId,
            StartedAt = x.StartedAt,
            ParticipantNames = string.Join(", ", participants.Where(p => p.ChatID == x.ChatId).Select(p => p.Name)),
            LastMessage = x.LastMessage,
            LastMessageAt = x.LastMessageAt,
            UnreadCount = x.UnreadCount
        }).ToList();
    }
}
