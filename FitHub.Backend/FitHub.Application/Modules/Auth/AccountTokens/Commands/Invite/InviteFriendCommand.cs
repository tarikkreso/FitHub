namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.Invite;

public sealed class InviteFriendCommand : IRequest
{
    public string Email { get; init; } = string.Empty;
    public string? Message { get; init; }
}
