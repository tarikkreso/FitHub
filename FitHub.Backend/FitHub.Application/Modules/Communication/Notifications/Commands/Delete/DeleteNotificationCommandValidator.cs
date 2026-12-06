namespace FitHub.Application.Modules.Communication.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandValidator : AbstractValidator<DeleteNotificationCommand>
{
    public DeleteNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
