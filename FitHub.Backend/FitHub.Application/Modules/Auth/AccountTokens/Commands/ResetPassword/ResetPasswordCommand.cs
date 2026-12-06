namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.ResetPassword;

public sealed class ResetPasswordCommand : IRequest
{
    public string Token { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
