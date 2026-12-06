namespace FitHub.Application.Modules.Auth.AccountTokens.Commands.Invite;

public sealed class InviteFriendCommandValidator : AbstractValidator<InviteFriendCommand>
{
    public InviteFriendCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(200);
        RuleFor(x => x.Message).MaximumLength(500);
    }
}
