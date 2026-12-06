namespace FitHub.Application.Modules.Training.ProgressPhotos.Queries.List;

public sealed class ListMyProgressPhotosQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<ListMyProgressPhotosQuery, PageResult<ProgressPhotoDto>>
{
    public async Task<PageResult<ProgressPhotoDto>> Handle(ListMyProgressPhotosQuery request, CancellationToken ct)
    {
        var userId = currentUser.UserId ?? throw new MarketUnauthorizedException("Authentication is required.");

        var q = ctx.ProgressPhotos.AsNoTracking().Where(x => x.UserID == userId && !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Pose))
            q = q.Where(x => x.Pose == request.Pose);

        if (request.From.HasValue)
            q = q.Where(x => x.TakenAt >= request.From.Value);

        if (request.To.HasValue)
            q = q.Where(x => x.TakenAt <= request.To.Value);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x => x.Note != null && EF.Functions.Like(x.Note, pattern, @"\"));
        }

        q = request.OldestFirst
            ? q.OrderBy(x => x.TakenAt).ThenBy(x => x.ProgressPhotoID)
            : q.OrderByDescending(x => x.TakenAt).ThenByDescending(x => x.ProgressPhotoID);

        var projected = q.Select(x => new ProgressPhotoDto
        {
            ProgressPhotoID = x.ProgressPhotoID,
            TakenAt = x.TakenAt,
            Pose = x.Pose,
            WeightKg = x.WeightKg,
            Note = x.Note
        });

        return await PageResult<ProgressPhotoDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
