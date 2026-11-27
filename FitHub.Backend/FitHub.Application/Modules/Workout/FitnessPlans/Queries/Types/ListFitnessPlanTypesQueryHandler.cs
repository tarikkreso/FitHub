namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.Types;

public sealed class ListFitnessPlanTypesQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListFitnessPlanTypesQuery, List<FitnessPlanTypeDto>>
{
    public async Task<List<FitnessPlanTypeDto>> Handle(ListFitnessPlanTypesQuery request, CancellationToken ct)
    {
        return await ctx.FitnessPlanTypes
            .AsNoTracking()
            .OrderBy(t => t.Title)
            .Select(t => new FitnessPlanTypeDto { TypeID = t.TypeID, Title = t.Title })
            .ToListAsync(ct);
    }
}
