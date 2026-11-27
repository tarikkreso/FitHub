namespace FitHub.Application.Modules.Workout.Workouts.Queries.List;

public sealed class ListWorkoutsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListWorkoutsQuery, PageResult<ListWorkoutsQueryDto>>
{
    public async Task<PageResult<ListWorkoutsQueryDto>> Handle(ListWorkoutsQuery request, CancellationToken ct)
    {
        var q = ctx.Workouts.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            q = q.Where(x =>
                EF.Functions.Like(x.Name, pattern, @"\") ||
                (x.Description != null && EF.Functions.Like(x.Description, pattern, @"\")));
        }

        if (request.CenterID.HasValue)
            q = q.Where(x => x.CenterID == request.CenterID.Value);

        if (request.UserID.HasValue)
            q = q.Where(x => x.UserID == request.UserID.Value);

        if (request.MinDuration.HasValue)
            q = q.Where(x => x.DurationinMinutes >= request.MinDuration.Value);

        if (request.MaxDuration.HasValue)
            q = q.Where(x => x.DurationinMinutes <= request.MaxDuration.Value);

        if (request.MinDifficulty.HasValue)
            q = q.Where(x => x.Difficulty >= request.MinDifficulty.Value);

        if (request.MaxDifficulty.HasValue)
            q = q.Where(x => x.Difficulty <= request.MaxDifficulty.Value);

        var projectedQuery = q
            .OrderBy(x => x.Name)
            .ThenBy(x => x.WorkoutID)
            .Select(x => new ListWorkoutsQueryDto
            {
                WorkoutID = x.WorkoutID,
                Name = x.Name,
                DurationInMinutes = x.DurationinMinutes,
                Difficulty = x.Difficulty,
                NumberOfRepetitions = x.NumberOfRepetitions,
                NumberOfSeries = x.NumberOfSeries,
                UpdatedAtUtc = x.UpdatedAtUTC,
                CenterID = x.CenterID,
                CenterName = x.Center != null ? x.Center.Name : null,
                UserID = x.UserID,
                TrainerName = x.User != null ? x.User.Name + " " + x.User.Surname : null
            });

        return await PageResult<ListWorkoutsQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
    }
}
