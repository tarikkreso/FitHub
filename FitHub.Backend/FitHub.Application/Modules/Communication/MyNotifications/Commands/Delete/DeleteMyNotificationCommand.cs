namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Delete;

public sealed class DeleteMyNotificationCommand : IRequest
{
    public int Id { get; init; }
}
