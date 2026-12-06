namespace FitHub.Application.Modules.Communication.Notifications.Queries.GetById;

public sealed class GetNotificationByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetNotificationByIdQuery, GetNotificationByIdQueryDto>
{
    public async Task<GetNotificationByIdQueryDto> Handle(GetNotificationByIdQuery request, CancellationToken ct)
    {
        return await ctx.Notifications
            .AsNoTracking()
            .Where(x => x.NotificationID == request.Id && !x.IsDeleted)
            .Select(x => new GetNotificationByIdQueryDto
            {
                NotificationID = x.NotificationID,
                Title = x.Title,
                Description = x.Description,
                Priority = x.Priority,
                Category = x.Category,
                CreatedAtUtc = x.CreatedAtUtc,
                CenterID = x.CenterID,
                CenterName = x.FitnessCenter != null ? x.FitnessCenter.Name : null,
                UserSenderID = x.UserSenderID,
                SenderName = x.UserSender != null ? x.UserSender.Name + " " + x.UserSender.Surname : null,
                TargetUserID = x.TargetUserID,
                RecipientsCount = x.Recipients.Count(r => !r.IsDeleted),
                ReadCount = x.Recipients.Count(r => !r.IsDeleted && r.IsRead)
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Notification (ID={request.Id}) doesn't exist.");
    }
}
