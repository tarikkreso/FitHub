namespace FitHub.Application.Modules.Communication.Notifications.Commands.Update;

public sealed class UpdateNotificationCommand : IRequest
{
    [JsonIgnore]
    public int Id { get; set; }
    public string Title { get; init; } = string.Empty;
    public string? Description { get; init; }
    public string Priority { get; init; } = "Normal";
    public string Category { get; init; } = "System";
}
