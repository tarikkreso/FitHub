namespace FitHub.Application.Modules.Training.FitnessPlans.Commands.Delete;

public sealed class DeleteFitnessPlanCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteFitnessPlanCommand>
{
    public async Task Handle(DeleteFitnessPlanCommand request, CancellationToken ct)
    {
        var entity = await ctx.FitnessPlans.FirstOrDefaultAsync(x => x.PlanID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Fitness plan (ID={request.Id}) doesn't exist.");

        entity.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);
    }
}
