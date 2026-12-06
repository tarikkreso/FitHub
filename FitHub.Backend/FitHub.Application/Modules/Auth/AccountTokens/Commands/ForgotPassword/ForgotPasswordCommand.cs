namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.ForgotPassword;

public sealed class ForgotPasswordCommand : IRequest
{
    public string Email { get; init; } = string.Empty;
}
