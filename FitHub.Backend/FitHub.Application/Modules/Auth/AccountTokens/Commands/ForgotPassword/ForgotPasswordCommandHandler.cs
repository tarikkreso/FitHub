using FitHub.Domain.Entities.Admin;
using FitHub.Shared.Options;
using Microsoft.Extensions.Options;

namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.ForgotPassword;

public sealed class ForgotPasswordCommandHandler(IAppDbContext ctx, TimeProvider clock, IOptions<AccountTokenOptions> options)
    : IRequestHandler<ForgotPasswordCommand>
{
    public async Task Handle(ForgotPasswordCommand request, CancellationToken ct)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await ctx.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.Email == email, ct);
        if (user is null)
            return;

        var now = clock.GetUtcNow().UtcDateTime;
        var rawToken = AccountToken.NewRawToken();

        ctx.UserTokens.Add(new UserTokens
        {
            UserID = user.UserID,
            Email = email,
            Purpose = AccountToken.PasswordReset,
            TokenHash = AccountToken.Hash(rawToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddMinutes(options.Value.PasswordResetMinutes)
        });

        var link = $"{options.Value.FrontendBaseUrl}/auth/reset-password?token={rawToken}";
        ctx.OutboundEmails.Add(new OutboundEmail
        {
            ToAddress = email,
            Subject = "Reset your FitHub password",
            Body =
                $"Hi {user.Name},{Environment.NewLine}{Environment.NewLine}" +
                $"Use this link to choose a new password (valid for {options.Value.PasswordResetMinutes} minutes):{Environment.NewLine}{link}{Environment.NewLine}{Environment.NewLine}" +
                "If you didn't ask for this, you can ignore this email.",
            Status = OutboundEmail.StatusPending,
            CreatedAtUtc = now
        });

        await ctx.SaveChangesAsync(ct);
    }
}
