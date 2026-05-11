namespace FitHub.Application.Modules.Communication.Chats.Queries.Access;

public sealed class CanAccessChatQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CanAccessChatQuery, bool>
{
    public async Task<bool> Handle(CanAccessChatQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            return false;

        var userId = currentUser.UserId.Value;
        var isAdmin = currentUser.RoleId == 3;

        return await ctx.Chats.AnyAsync(x => x.ChatID == request.ChatId && !x.IsDeleted && x.IsActive, ct)
            && (isAdmin || await ctx.ChatsUsers.AnyAsync(x => x.ChatID == request.ChatId && x.UserID == userId && !x.IsDeleted, ct));
    }
}
