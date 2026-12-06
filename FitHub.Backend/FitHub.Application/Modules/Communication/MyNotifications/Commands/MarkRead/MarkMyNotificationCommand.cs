namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkRead;

public sealed class MarkMyNotificationCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public bool IsRead { get; init; }
}
