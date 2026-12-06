using FitHub.Shared.Constants;

namespace FitHub.Application.Modules.Workout.FitnessPlans;

public static class PlanAccess
{
    public static async Task<bool> HasAccessAsync(IAppDbContext ctx, IAppCurrentUser currentUser, int planId, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            return false;

        if (currentUser.RoleId is RoleIds.Admin or RoleIds.Manager)
            return true;

        var userId = currentUser.UserId.Value;

        if (await ctx.FitnessPlans.AnyAsync(p => p.PlanID == planId && p.UserID == userId, ct))
            return true;

        return await ctx.Orders.AnyAsync(o =>
            !o.IsDeleted &&
            o.UserID == userId &&
            OrderStatuses.RevenueRecognized.Contains(o.Status) &&
            o.Items.Any(i => i.FitnessPlanID == planId), ct);
    }
}
