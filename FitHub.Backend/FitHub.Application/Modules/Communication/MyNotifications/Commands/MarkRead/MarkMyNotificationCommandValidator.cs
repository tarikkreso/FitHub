namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkRead;

public sealed class MarkMyNotificationCommandValidator : AbstractValidator<MarkMyNotificationCommand>
{
    public MarkMyNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
