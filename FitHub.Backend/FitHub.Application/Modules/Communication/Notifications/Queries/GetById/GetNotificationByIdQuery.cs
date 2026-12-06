namespace FitHub.Application.Modules.Communication.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQuery : IRequest<GetNotificationByIdQueryDto>
{
    public int Id { get; init; }
}
