namespace FitHub.Application.Modules.Workout.Workouts.Queries.GetById;

public sealed class GetWorkoutByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetWorkoutByIdQuery, GetWorkoutByIdQueryDto>
{
    public async Task<GetWorkoutByIdQueryDto> Handle(GetWorkoutByIdQuery request, CancellationToken ct)
    {
        return await ctx.Workouts
            .AsNoTracking()
            .Where(w => w.WorkoutID == request.Id && !w.IsDeleted)
            .Select(w => new GetWorkoutByIdQueryDto
            {
                WorkoutID = w.WorkoutID,
                Name = w.Name,
                DurationInMinutes = w.DurationinMinutes,
                Description = w.Description,
                Difficulty = w.Difficulty,
                NumberOfRepetitions = w.NumberOfRepetitions,
                NumberOfSeries = w.NumberOfSeries,
                UpdatedAtUtc = w.UpdatedAtUTC,
                CenterID = w.CenterID,
                CenterName = w.Center != null ? w.Center.Name : null,
                UserID = w.UserID,
                TrainerName = w.User != null ? w.User.Name + " " + w.User.Surname : null
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Workout (ID={request.Id}) doesn't exist.");
    }
}
