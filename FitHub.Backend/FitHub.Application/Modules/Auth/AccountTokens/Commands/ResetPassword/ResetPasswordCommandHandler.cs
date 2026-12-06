namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.ResetPassword;

public sealed class ResetPasswordCommandHandler(IAppDbContext ctx, TimeProvider clock, IPasswordHasher<FitHub.Domain.Entities.Identity.Users> hasher)
    : IRequestHandler<ResetPasswordCommand>
{
    public async Task Handle(ResetPasswordCommand request, CancellationToken ct)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var hash = AccountToken.Hash(request.Token.Trim());

        var token = await ctx.UserTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash && t.Purpose == AccountToken.PasswordReset, ct);

        if (token?.User is null || token.UsedAtUtc != null || token.ExpiresAtUtc < now)
            throw new MarketBusinessRuleException("auth.invalid_reset_link", "This reset link is invalid or has expired.", 400);

        token.User.PasswordHash = hasher.HashPassword(token.User, request.NewPassword);
        token.User.TokenVersion = (token.User.TokenVersion ?? 0) + 1;
        token.UsedAtUtc = now;

        await ctx.SaveChangesAsync(ct);
    }
}
