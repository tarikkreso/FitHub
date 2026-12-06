using FitHub.Domain.Entities.Admin;
using FitHub.Shared.Options;
using Microsoft.Extensions.Options;

namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.Invite;

public sealed class InviteFriendCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    TimeProvider clock,
    IOptions<AccountTokenOptions> options)
    : IRequestHandler<InviteFriendCommand>
{
    public async Task Handle(InviteFriendCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        var email = request.Email.Trim().ToLowerInvariant();
        var now = clock.GetUtcNow().UtcDateTime;

        if (await ctx.Users.AnyAsync(u => !u.IsDeleted && u.Email == email, ct))
            throw new MarketConflictException("This person already has a FitHub account.");

        var sentToday = await ctx.UserTokens.CountAsync(t =>
            t.Purpose == AccountToken.Invite && t.InvitedByUserID == userId && t.CreatedAtUtc >= now.AddDays(-1), ct);
        if (sentToday >= options.Value.InvitesPerDay)
            throw new MarketBusinessRuleException("auth.invite_limit", $"You can send up to {options.Value.InvitesPerDay} invites per day.", 400);

        var inviterName = await ctx.Users.Where(u => u.UserID == userId).Select(u => u.Name).FirstOrDefaultAsync(ct);
        var rawToken = AccountToken.NewRawToken();

        ctx.UserTokens.Add(new UserTokens
        {
            Email = email,
            Purpose = AccountToken.Invite,
            TokenHash = AccountToken.Hash(rawToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(options.Value.InviteDays),
            InvitedByUserID = userId
        });

        var link = $"{options.Value.FrontendBaseUrl}/auth/register?invite={rawToken}";
        var personalMessage = string.IsNullOrWhiteSpace(request.Message) ? "" : $"\"{request.Message.Trim()}\"{Environment.NewLine}{Environment.NewLine}";
        ctx.OutboundEmails.Add(new OutboundEmail
        {
            ToAddress = email,
            Subject = $"{inviterName} invited you to FitHub",
            Body =
                $"Hi,{Environment.NewLine}{Environment.NewLine}{inviterName} invited you to train with them on FitHub.{Environment.NewLine}{Environment.NewLine}" +
                personalMessage +
                $"Create your account here (valid for {options.Value.InviteDays} days):{Environment.NewLine}{link}",
            Status = OutboundEmail.StatusPending,
            CreatedAtUtc = now
        });

        await ctx.SaveChangesAsync(ct);
    }
}
