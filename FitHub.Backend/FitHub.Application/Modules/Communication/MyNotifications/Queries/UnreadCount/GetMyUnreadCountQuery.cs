namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.UnreadCount;

public sealed class GetMyUnreadCountQuery : IRequest<GetMyUnreadCountQueryDto>
{
}

public sealed class GetMyUnreadCountQueryDto
{
    public int Total { get; init; }
    public int High { get; init; }
}
