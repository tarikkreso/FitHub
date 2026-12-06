namespace FitHub.Application.Modules.Admin.AdminHome.Queries.GetSummary;

public sealed class GetAdminHomeSummaryQueryHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<GetAdminHomeSummaryQuery, GetAdminHomeSummaryQueryDto>
{
    private const int MemberRoleId = 1;

    public async Task<GetAdminHomeSummaryQueryDto> Handle(GetAdminHomeSummaryQuery request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var centerId = currentUser.CenterId;
        var now = clock.GetUtcNow().UtcDateTime;
        var today = now.Date;
        var monthStart = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
        var weekAgo = now.AddDays(-7);

        var plans = ctx.FitnessPlans.AsNoTracking().Where(x => !x.IsDeleted);
        var users = ctx.Users.AsNoTracking().Where(x => !x.IsDeleted);
        var orders = ctx.Orders.AsNoTracking().Where(x => !x.IsDeleted);
        var reviews = ctx.Reviews.AsNoTracking().Where(x => !x.IsDeleted);

        if (centerId.HasValue)
        {
            plans = plans.Where(x => x.CenterID == centerId.Value);
            users = users.Where(x => x.CenterID == centerId.Value);
            orders = orders.Where(x => x.CenterID == centerId.Value);
            reviews = reviews.Where(x => x.CenterID == centerId.Value);
        }

        var me = await ctx.Users.AsNoTracking()
            .Where(x => x.UserID == currentUser.UserId.Value)
            .Select(x => x.Name)
            .FirstOrDefaultAsync(ct);

        var centerName = centerId.HasValue
            ? await ctx.FitnessCenters.AsNoTracking()
                .Where(x => x.CenterID == centerId.Value)
                .Select(x => x.Name)
                .FirstOrDefaultAsync(ct)
            : null;

        return new GetAdminHomeSummaryQueryDto
        {
            UserName = me ?? string.Empty,
            CenterName = centerName,
            ActivePlans = await plans.CountAsync(ct),
            Members = await users.CountAsync(x => x.RoleID == MemberRoleId, ct),
            Staff = await users.CountAsync(x => x.RoleID != MemberRoleId, ct),
            OrdersToday = await orders.CountAsync(x => x.CreatedAt >= today, ct),
            RevenueThisMonth = await orders
                .Where(x => x.CreatedAt >= monthStart && (x.Status == "Paid" || x.Status == "Completed"))
                .SumAsync(x => x.TotalAmount, ct),
            PendingOrders = await orders.CountAsync(x => x.Status == "Pending", ct),
            NewReviews = await reviews.CountAsync(x => x.CreatedAtUTC >= weekAgo, ct),
            RecentOrders = await orders
                .OrderByDescending(x => x.CreatedAt)
                .Take(5)
                .Select(x => new RecentOrderDto
                {
                    OrderID = x.OrderID,
                    Customer = x.FirstName + " " + x.LastName,
                    TotalAmount = x.TotalAmount,
                    Status = x.Status,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync(ct),
            RecentPlans = await plans
                .OrderByDescending(x => x.CreatedAtUtc)
                .Take(5)
                .Select(x => new RecentPlanDto
                {
                    PlanID = x.PlanID,
                    Title = x.Title,
                    Price = x.Price,
                    CreatedAtUtc = x.CreatedAtUtc
                })
                .ToListAsync(ct)
        };
    }
}
