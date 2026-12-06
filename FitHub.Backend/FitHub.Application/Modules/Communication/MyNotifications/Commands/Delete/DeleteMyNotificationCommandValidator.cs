namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Delete;

public sealed class DeleteMyNotificationCommandValidator : AbstractValidator<DeleteMyNotificationCommand>
{
    public DeleteMyNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
