namespace FitHub.Application.Modules.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommandHandler(
    IAppDbContext ctx,
    IAppCurrentUser currentUser,
    IPasswordHasher<FitHub.Domain.Entities.Identity.Users> hasher)
    : IRequestHandler<ChangePasswordCommand, Unit>
{
    public async Task<Unit> Handle(ChangePasswordCommand request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authenticated user is required.");

        var user = await ctx.Users.FirstOrDefaultAsync(x => x.UserID == userId && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException("User was not found.");

        var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
        if (verification == PasswordVerificationResult.Failed)
            throw new MarketBusinessRuleException("auth.invalid_password", "Current password is not valid.", statusCode: 400);

        user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
        user.TokenVersion = (user.TokenVersion ?? 0) + 1;

        await ctx.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
