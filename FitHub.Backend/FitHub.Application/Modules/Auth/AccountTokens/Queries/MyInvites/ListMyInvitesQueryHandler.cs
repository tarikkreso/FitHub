namespace FitHub.Application.Modules.Auth.AccountTokens.Queries.MyInvites;

public sealed class ListMyInvitesQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<ListMyInvitesQuery, List<MyInviteDto>>
{
    public async Task<List<MyInviteDto>> Handle(ListMyInvitesQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        var now = clock.GetUtcNow().UtcDateTime;

        return await ctx.UserTokens
            .AsNoTracking()
            .Where(t => t.Purpose == AccountToken.Invite && t.InvitedByUserID == userId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .Take(20)
            .Select(t => new MyInviteDto
            {
                Email = t.Email,
                SentAtUtc = t.CreatedAtUtc,
                Status = t.UsedAtUtc != null ? "Accepted" : t.ExpiresAtUtc < now ? "Expired" : "Pending"
            })
            .ToListAsync(ct);
    }
}
