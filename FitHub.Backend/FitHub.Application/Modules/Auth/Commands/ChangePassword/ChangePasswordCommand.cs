namespace FitHub.Application.Modules.Auth.Commands.ChangePassword;

public sealed class ChangePasswordCommand : IRequest<Unit>
{
    public string CurrentPassword { get; init; } = string.Empty;
    public string NewPassword { get; init; } = string.Empty;
}
