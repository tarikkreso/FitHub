using FitHub.Application.Modules.Communication.Chats.Queries.List;
using FitHub.Domain.Entities.Communication;

namespace FitHub.Application.Modules.Communication.Chats.Commands.FindOrCreate;

public sealed class FindOrCreateChatCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<FindOrCreateChatCommand, ChatListItemDto>
{
    public async Task<ChatListItemDto> Handle(FindOrCreateChatCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedAccessException("Niste prijavljeni.");

        var currentUserId = currentUser.UserId.Value;
        if (request.ParticipantUserId == currentUserId)
            throw new ValidationException("Ne možete kreirati razgovor sami sa sobom.");

        var participantExists = await ctx.Users.AnyAsync(x => x.UserID == request.ParticipantUserId && !x.IsDeleted, ct);
        if (!participantExists)
            throw new KeyNotFoundException($"User with ID {request.ParticipantUserId} was not found.");

        var chatId = await ctx.ChatsUsers
            .Where(x => !x.IsDeleted && (x.UserID == currentUserId || x.UserID == request.ParticipantUserId))
            .GroupBy(x => x.ChatID)
            .Where(g => g.Select(x => x.UserID).Distinct().Count() == 2)
            .Select(g => g.Key)
            .FirstOrDefaultAsync(ct);

        if (chatId == 0)
        {
            var chat = new FitHub.Domain.Entities.Communication.Chats
            {
                ChatID = 0,
                StartedAt = DateTime.UtcNow,
                IsActive = true,
                IsDeleted = false
            };

            ctx.Chats.Add(chat);
            await ctx.SaveChangesAsync(ct);
            chatId = chat.ChatID;

            ctx.ChatsUsers.Add(new ChatsUsers { ChatsUsersID = 0, ChatID = chatId, Chat = null!, UserID = currentUserId, User = null!, IsDeleted = false });
            ctx.ChatsUsers.Add(new ChatsUsers { ChatsUsersID = 0, ChatID = chatId, Chat = null!, UserID = request.ParticipantUserId, User = null!, IsDeleted = false });
            await ctx.SaveChangesAsync(ct);
        }

        var participantNames = await ctx.ChatsUsers
            .Where(x => x.ChatID == chatId && !x.IsDeleted)
            .Select(x => x.User.Name + " " + x.User.Surname)
            .ToListAsync(ct);

        return new ChatListItemDto
        {
            ChatId = chatId,
            StartedAt = await ctx.Chats.Where(x => x.ChatID == chatId).Select(x => x.StartedAt).FirstAsync(ct),
            ParticipantNames = string.Join(", ", participantNames),
            LastMessage = await ctx.Messages.Where(x => x.ChatID == chatId && !x.IsDeleted).OrderByDescending(x => x.SentAt).Select(x => x.Content).FirstOrDefaultAsync(ct),
            LastMessageAt = await ctx.Messages.Where(x => x.ChatID == chatId && !x.IsDeleted).OrderByDescending(x => x.SentAt).Select(x => (DateTime?)x.SentAt).FirstOrDefaultAsync(ct),
            UnreadCount = await ctx.Messages.CountAsync(x => x.ChatID == chatId && !x.IsDeleted && x.UserSenderID != currentUserId && x.Status != "Read", ct)
        };
    }
}
