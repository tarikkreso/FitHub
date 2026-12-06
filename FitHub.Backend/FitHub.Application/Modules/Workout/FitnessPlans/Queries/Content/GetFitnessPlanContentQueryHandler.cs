namespace FitHub.Application.Modules.Workout.FitnessPlans.Queries.Content;

public sealed class GetFitnessPlanContentQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser)
    : IRequestHandler<GetFitnessPlanContentQuery, GetFitnessPlanContentQueryDto>
{
    public async Task<GetFitnessPlanContentQueryDto> Handle(GetFitnessPlanContentQuery request, CancellationToken ct)
    {
        if (!await ctx.FitnessPlans.AnyAsync(p => p.PlanID == request.PlanId && !p.IsDeleted, ct))
            throw new MarketNotFoundException($"Fitness plan (ID={request.PlanId}) doesn't exist.");

        var hasAccess = await PlanAccess.HasAccessAsync(ctx, currentUser, request.PlanId, ct);

        var sessions = await ctx.FitnessPlanSessions
            .AsNoTracking()
            .Where(s => s.PlanID == request.PlanId && !s.IsDeleted)
            .OrderBy(s => s.WeekNumber)
            .Select(s => new PlanSessionDto
            {
                SessionID = s.SessionID,
                WeekNumber = s.WeekNumber,
                Title = s.Title,
                IsPreview = s.IsPreview,
                IsLocked = !hasAccess && !s.IsPreview,
                Content = hasAccess || s.IsPreview ? s.Content : null
            })
            .ToListAsync(ct);

        return new GetFitnessPlanContentQueryDto
        {
            HasAccess = hasAccess,
            LockedCount = sessions.Count(s => s.IsLocked),
            Sessions = sessions
        };
    }
}
