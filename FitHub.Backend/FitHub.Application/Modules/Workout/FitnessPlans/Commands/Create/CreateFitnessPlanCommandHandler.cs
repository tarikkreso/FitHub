using FitnessPlanEntity = FitHub.Domain.Entities.Training.FitnessPlans;

namespace FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;

public sealed class CreateFitnessPlanCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<CreateFitnessPlanCommand, int>
{
    public async Task<int> Handle(CreateFitnessPlanCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var centerId = request.CenterID ?? currentUser.CenterId
            ?? throw new MarketBusinessRuleException(
                "fitness_plan.center_required", "Fitness center is required.", 400);

        if (!await ctx.FitnessCenters.AnyAsync(c => c.CenterID == centerId && !c.IsDeleted, ct))
            throw new MarketNotFoundException($"Fitness center (ID={centerId}) doesn't exist.");

        if (!await ctx.FitnessPlanTypes.AnyAsync(t => t.TypeID == request.FitnessPlanTypeID, ct))
            throw new MarketNotFoundException($"Fitness plan type (ID={request.FitnessPlanTypeID}) doesn't exist.");

        var entity = new FitnessPlanEntity
        {
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            Difficulty = string.IsNullOrWhiteSpace(request.Difficulty) ? null : request.Difficulty.Trim(),
            Price = request.Price,
            DailyDurationInMinutes = request.DailyDurationInMinutes,
            DurationInWeeks = request.DurationInWeeks,
            ReviewsNumber = 0,
            AverageRating = 0,
            CenterID = centerId,
            FitnessPlanTypeID = request.FitnessPlanTypeID,
            UserID = currentUser.UserId.Value,
            IsDeleted = false,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime,
            Variants = FitnessPlanVariantDefaults.Create(request.Price),
            Sessions = FitnessPlanSessionDefaults.Create(request.Title.Trim(), request.DurationInWeeks)
        };

        ctx.FitnessPlans.Add(entity);
        await ctx.SaveChangesAsync(ct);

        return entity.PlanID;
    }
}
