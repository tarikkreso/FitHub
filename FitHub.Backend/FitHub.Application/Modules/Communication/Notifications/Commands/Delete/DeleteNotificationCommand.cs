namespace FitHub.Application.Modules.Communication.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommand : IRequest
{
    public int Id { get; init; }
}
