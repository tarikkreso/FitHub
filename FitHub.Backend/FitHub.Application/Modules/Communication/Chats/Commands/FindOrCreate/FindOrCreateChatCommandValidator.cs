namespace FitHub.Application.Modules.Communication.Chats.Commands.FindOrCreate;

public sealed class FindOrCreateChatCommandValidator : AbstractValidator<FindOrCreateChatCommand>
{
    public FindOrCreateChatCommandValidator()
    {
        RuleFor(x => x.ParticipantUserId).GreaterThan(0);
    }
}
