using FitHub.Application.Modules.Communication.Chats.Queries.List;
using FitHub.Domain.Entities.Communication;

namespace FitHub.Application.Modules.Communication.Chats.Commands.FindOrCreate;

public sealed class FindOrCreateChatCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<FindOrCreateChatCommand, ChatListItemDto>
{
    public async Task<ChatListItemDto> Handle(FindOrCreateChatCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var currentUserId = currentUser.UserId.Value;
        if (request.ParticipantUserId == currentUserId)
            throw new ValidationException("Ne mozete kreirati razgovor sami sa sobom.");

        var current = await ctx.Users
            .AsNoTracking()
            .Where(x => x.UserID == currentUserId && !x.IsDeleted && x.Status == "Active")
            .Select(x => new { x.UserID, x.RoleID })
            .FirstOrDefaultAsync(ct);
        if (current is null)
            throw new MarketUnauthorizedException("User was not found.");

        var participant = await ctx.Users
            .AsNoTracking()
            .Where(x => x.UserID == request.ParticipantUserId && !x.IsDeleted && x.Status == "Active" && x.RoleID != 3)
            .Select(x => new { x.UserID, x.RoleID })
            .FirstOrDefaultAsync(ct);
        if (participant is null)
            throw new MarketNotFoundException($"User with ID {request.ParticipantUserId} was not found.");

        if (!await CanCreateTrainerClientChat(current.UserID, current.RoleID, participant.UserID, participant.RoleID, ct))
            throw new MarketUnauthorizedException("Chat is allowed only between a trainer and a client who bought that trainer's plan.");

        var chatId = await ctx.ChatsUsers
            .Where(x => !x.IsDeleted)
            .GroupBy(x => x.ChatID)
            .Where(g =>
                g.Select(x => x.UserID).Distinct().Count() == 2 &&
                g.Any(x => x.UserID == currentUserId) &&
                g.Any(x => x.UserID == request.ParticipantUserId))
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

    private async Task<bool> CanCreateTrainerClientChat(int currentUserId, int currentRoleId, int participantUserId, int participantRoleId, CancellationToken ct)
    {
        if (currentRoleId == 1 && participantRoleId == 2)
            return await HasPurchasedTrainerPlan(clientUserId: currentUserId, trainerUserId: participantUserId, ct);

        if (currentRoleId == 2 && participantRoleId == 1)
            return await HasPurchasedTrainerPlan(clientUserId: participantUserId, trainerUserId: currentUserId, ct);

        return false;
    }

    private async Task<bool> HasPurchasedTrainerPlan(int clientUserId, int trainerUserId, CancellationToken ct)
    {
        return await ctx.Orders.AnyAsync(order =>
            !order.IsDeleted &&
            order.UserID == clientUserId &&
            (order.Status == "Paid" || order.Status == "Completed") &&
            order.Items.Any(item => item.FitnessPlan.UserID == trainerUserId), ct);
    }
}
