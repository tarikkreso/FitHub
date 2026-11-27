namespace FitHub.Application.Modules.Workout.FitnessPlans.Commands.Update;

public sealed class UpdateFitnessPlanCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<UpdateFitnessPlanCommand>
{
    public async Task Handle(UpdateFitnessPlanCommand request, CancellationToken ct)
    {
        var entity = await ctx.FitnessPlans.FirstOrDefaultAsync(x => x.PlanID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Fitness plan (ID={request.Id}) doesn't exist.");

        if (!await ctx.FitnessPlanTypes.AnyAsync(t => t.TypeID == request.FitnessPlanTypeID, ct))
            throw new MarketNotFoundException($"Fitness plan type (ID={request.FitnessPlanTypeID}) doesn't exist.");

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Difficulty = string.IsNullOrWhiteSpace(request.Difficulty) ? null : request.Difficulty.Trim();
        entity.Price = request.Price;
        entity.DailyDurationInMinutes = request.DailyDurationInMinutes;
        entity.DurationInWeeks = request.DurationInWeeks;
        entity.FitnessPlanTypeID = request.FitnessPlanTypeID;
        entity.ModifiedAtUtc = clock.GetUtcNow().UtcDateTime;

        await ctx.SaveChangesAsync(ct);
    }
}
