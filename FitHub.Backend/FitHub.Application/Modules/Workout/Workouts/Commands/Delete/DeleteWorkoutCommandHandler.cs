namespace FitHub.Application.Modules.Workout.Workouts.Commands.Delete;

public sealed class DeleteWorkoutCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteWorkoutCommand>
{
    public async Task Handle(DeleteWorkoutCommand request, CancellationToken ct)
    {
        var entity = await ctx.Workouts.FirstOrDefaultAsync(x => x.WorkoutID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Workout (ID={request.Id}) doesn't exist.");

        entity.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);
    }
}
