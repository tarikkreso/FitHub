using ExerciseEntity = FitHub.Domain.Entities.Training.Exercises;

namespace FitHub.Application.Modules.Workout.Exercises.Commands.Create;

public sealed class CreateExerciseCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<CreateExerciseCommand, int>
{
    public async Task<int> Handle(CreateExerciseCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var centerId = request.CenterID ?? currentUser.CenterId
            ?? throw new MarketBusinessRuleException(
                "exercise.center_required", "Fitness center is required.", 400);

        bool centerExists = await ctx.FitnessCenters
            .AsNoTracking()
            .AnyAsync(c => c.CenterID == centerId && !c.IsDeleted, ct);
        if (!centerExists)
            throw new MarketNotFoundException($"Fitness center (ID={centerId}) doesn't exist.");

        var entity = new ExerciseEntity
        {
            ExerciseID = 0,
            Title = request.Title.Trim(),
            Description = NormalizeOptional(request.Description),
            ImageURL = NormalizeOptional(request.ImageURL),
            VideoURL = NormalizeOptional(request.VideoURL),
            CenterID = centerId,
            Center = null!,
            UserID = currentUser.UserId.Value,
            User = null!,
            IsDeleted = false
        };

        ctx.Exercises.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.ExerciseID;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
