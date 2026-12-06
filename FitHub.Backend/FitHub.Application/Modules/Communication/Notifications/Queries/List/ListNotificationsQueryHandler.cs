namespace FitHub.Application.Modules.Communication.Notifications.Queries.List;

public sealed class ListNotificationsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListNotificationsQuery, PageResult<ListNotificationsQueryDto>>
{
    public async Task<PageResult<ListNotificationsQueryDto>> Handle(ListNotificationsQuery request, CancellationToken ct)
    {
        var q = ctx.Notifications.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Title, pattern, @"\") ||
                (x.Description != null && EF.Functions.Like(x.Description, pattern, @"\")));
        }

        if (request.CenterID.HasValue)
            q = q.Where(x => x.CenterID == request.CenterID.Value);

        if (!string.IsNullOrWhiteSpace(request.Priority))
            q = q.Where(x => x.Priority == request.Priority);

        if (!string.IsNullOrWhiteSpace(request.Category))
            q = q.Where(x => x.Category == request.Category);

        if (request.CreatedFrom.HasValue)
            q = q.Where(x => x.CreatedAtUtc >= request.CreatedFrom.Value);

        if (request.CreatedTo.HasValue)
            q = q.Where(x => x.CreatedAtUtc <= request.CreatedTo.Value);

        var projectedQuery = q
            .OrderByDescending(x => x.CreatedAtUtc)
            .ThenByDescending(x => x.NotificationID)
            .Select(x => new ListNotificationsQueryDto
            {
                NotificationID = x.NotificationID,
                Title = x.Title,
                Priority = x.Priority,
                Category = x.Category,
                CreatedAtUtc = x.CreatedAtUtc,
                CenterName = x.FitnessCenter != null ? x.FitnessCenter.Name : null,
                SenderName = x.UserSender != null ? x.UserSender.Name + " " + x.UserSender.Surname : null,
                RecipientsCount = x.Recipients.Count(r => !r.IsDeleted),
                ReadCount = x.Recipients.Count(r => !r.IsDeleted && r.IsRead)
            });

        return await PageResult<ListNotificationsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
