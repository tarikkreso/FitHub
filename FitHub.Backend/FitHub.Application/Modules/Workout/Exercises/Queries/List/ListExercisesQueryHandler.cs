namespace FitHub.Application.Modules.Workout.Exercises.Queries.List;

public sealed class ListExercisesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListExercisesQuery, PageResult<ListExercisesQueryDto>>
{
    public async Task<PageResult<ListExercisesQueryDto>> Handle(ListExercisesQuery request, CancellationToken ct)
    {
        var q = ctx.Exercises.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Title, pattern, @"\") ||
                (x.Description != null && EF.Functions.Like(x.Description, pattern, @"\")));
        }

        if (request.CenterID.HasValue)
            q = q.Where(x => x.CenterID == request.CenterID.Value);

        if (request.UserID.HasValue)
            q = q.Where(x => x.UserID == request.UserID.Value);

        if (request.HasImage.HasValue)
            q = request.HasImage.Value
                ? q.Where(x => x.ImageURL != null && x.ImageURL != "")
                : q.Where(x => x.ImageURL == null || x.ImageURL == "");

        if (request.HasVideo.HasValue)
            q = request.HasVideo.Value
                ? q.Where(x => x.VideoURL != null && x.VideoURL != "")
                : q.Where(x => x.VideoURL == null || x.VideoURL == "");

        q = request.SortBy switch
        {
            "title_desc" => q.OrderByDescending(x => x.Title).ThenBy(x => x.ExerciseID),
            "id_desc" => q.OrderByDescending(x => x.ExerciseID),
            _ => q.OrderBy(x => x.Title).ThenBy(x => x.ExerciseID)
        };

        var projectedQuery = q
            .Select(x => new ListExercisesQueryDto
            {
                ExerciseID = x.ExerciseID,
                Title = x.Title,
                Description = x.Description,
                ImageURL = x.ImageURL,
                VideoURL = x.VideoURL,
                CenterID = x.CenterID,
                CenterName = x.Center != null ? x.Center.Name : null,
                UserID = x.UserID,
                TrainerName = x.User != null ? x.User.Name + " " + x.User.Surname : null
            });

        return await PageResult<ListExercisesQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
