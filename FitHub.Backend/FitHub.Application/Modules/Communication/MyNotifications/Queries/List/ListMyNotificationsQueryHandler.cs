namespace FitHub.Application.Modules.Communication.MyNotifications.Queries.List;

public sealed class ListMyNotificationsQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyNotificationsQuery, PageResult<ListMyNotificationsQueryDto>>
{
    public async Task<PageResult<ListMyNotificationsQueryDto>> Handle(ListMyNotificationsQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");
        var rules = await MyNotificationRules.LoadAsync(ctx, userId, ct);

        var q = rules.Apply(ctx.UserNotifications
            .AsNoTracking()
            .Where(x => x.UserID == userId && !x.IsDeleted && !x.Notification!.IsDeleted));

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Notification!.Title, pattern, @"\") ||
                (x.Notification!.Description != null && EF.Functions.Like(x.Notification!.Description, pattern, @"\")));
        }

        if (request.IsRead.HasValue)
            q = q.Where(x => x.IsRead == request.IsRead.Value);

        if (!string.IsNullOrWhiteSpace(request.Priority))
            q = q.Where(x => x.Notification!.Priority == request.Priority);

        if (!string.IsNullOrWhiteSpace(request.Category))
            q = q.Where(x => x.Notification!.Category == request.Category);

        var highlight = rules.HighlightHighPriority;

        var projectedQuery = q
            .OrderByDescending(x => x.Notification!.CreatedAtUtc)
            .ThenByDescending(x => x.UserNotificationID)
            .Select(x => new ListMyNotificationsQueryDto
            {
                UserNotificationID = x.UserNotificationID,
                Title = x.Notification!.Title,
                Description = x.Notification!.Description,
                Priority = x.Notification!.Priority,
                Category = x.Notification!.Category,
                CreatedAtUtc = x.Notification!.CreatedAtUtc,
                SenderName = x.Notification!.UserSender != null
                    ? x.Notification!.UserSender.Name + " " + x.Notification!.UserSender.Surname
                    : null,
                IsRead = x.IsRead,
                IsHighlighted = highlight && x.Notification!.Priority == "High"
            });

        return await PageResult<ListMyNotificationsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
