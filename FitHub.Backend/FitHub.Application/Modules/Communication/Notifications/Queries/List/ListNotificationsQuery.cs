namespace FitHub.Application.Modules.Communication.Notifications.Queries.List;

public sealed class ListNotificationsQuery : BasePagedQuery<ListNotificationsQueryDto>
{
    public string? Search { get; init; }
    public int? CenterID { get; init; }
    public string? Priority { get; init; }
    public string? Category { get; init; }
    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }
}
