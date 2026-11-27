namespace FitHub.Application.Modules.Workout.Workouts.Commands.Update;

public sealed class UpdateWorkoutCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<UpdateWorkoutCommand>
{
    public async Task Handle(UpdateWorkoutCommand request, CancellationToken ct)
    {
        var entity = await ctx.Workouts.FirstOrDefaultAsync(x => x.WorkoutID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Workout (ID={request.Id}) doesn't exist.");

        entity.Name = request.Name.Trim();
        entity.DurationinMinutes = request.DurationInMinutes;
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Difficulty = request.Difficulty;
        entity.NumberOfRepetitions = request.NumberOfRepetitions;
        entity.NumberOfSeries = request.NumberOfSeries;
        entity.UpdatedAtUTC = clock.GetUtcNow().UtcDateTime;

        await ctx.SaveChangesAsync(ct);
    }
}
