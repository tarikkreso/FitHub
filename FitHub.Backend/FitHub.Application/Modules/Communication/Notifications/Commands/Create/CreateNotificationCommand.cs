namespace FitHub.Application.Modules.Communication.Notifications.Commands.Create;

public sealed class CreateNotificationCommand : IRequest<int>
{
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Priority { get; init; } = "Normal";
    public string Category { get; init; } = "System";
    public int? CenterID { get; init; }
    public int? TargetUserID { get; init; }
}
