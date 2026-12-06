namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.List;

public sealed class ListMyNotificationsQuery : BasePagedQuery<ListMyNotificationsQueryDto>
{
    public string? Search { get; init; }
    public bool? IsRead { get; init; }
    public string? Priority { get; init; }
    public string? Category { get; init; }
}
