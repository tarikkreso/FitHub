using WorkoutEntity = FitHub.Domain.Entities.Training.Workouts;

namespace FitHub.Application.Modules.Workout.Workouts.Commands.Create;

public sealed class CreateWorkoutCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateWorkoutCommand, int>
{
    public async Task<int> Handle(CreateWorkoutCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var centerId = request.CenterID ?? currentUser.CenterId
            ?? throw new MarketBusinessRuleException(
                "workout.center_required", "Fitness center is required.", 400);

        bool centerExists = await ctx.FitnessCenters
            .AsNoTracking()
            .AnyAsync(c => c.CenterID == centerId && !c.IsDeleted, ct);
        if (!centerExists)
            throw new MarketNotFoundException($"Fitness center (ID={centerId}) doesn't exist.");

        var entity = new WorkoutEntity
        {
            WorkoutID = 0,
            Name = request.Name.Trim(),
            DurationinMinutes = request.DurationInMinutes,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Difficulty = request.Difficulty,
            NumberOfRepetitions = request.NumberOfRepetitions,
            NumberOfSeries = request.NumberOfSeries,
            CenterID = centerId,
            Center = null!,
            UserID = currentUser.UserId.Value,
            User = null!,
            IsDeleted = false
        };

        ctx.Workouts.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.WorkoutID;
    }
}
