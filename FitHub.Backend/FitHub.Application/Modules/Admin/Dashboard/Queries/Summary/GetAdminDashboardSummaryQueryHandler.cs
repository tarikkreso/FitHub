namespace FitHub.Application.Modules.Admin.Dashboard.Queries.Summary;

public sealed class GetAdminDashboardSummaryQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAdminDashboardSummaryQuery, GetAdminDashboardSummaryQueryDto>
{
    public async Task<GetAdminDashboardSummaryQueryDto> Handle(GetAdminDashboardSummaryQuery request, CancellationToken ct)
    {
        var revenueByMonth = await ctx.Orders
            .AsNoTracking()
            .Where(x => !x.IsDeleted)
            .GroupBy(x => new { x.CreatedAt.Year, x.CreatedAt.Month })
            .OrderBy(x => x.Key.Year)
            .ThenBy(x => x.Key.Month)
            .Select(x => new AdminRevenuePointDto
            {
                Month = x.Key.Year + "-" + x.Key.Month.ToString("00"),
                Revenue = x.Sum(o => o.TotalAmount)
            })
            .ToListAsync(ct);

        return new GetAdminDashboardSummaryQueryDto
        {
            UsersCount = await ctx.Users.AsNoTracking().CountAsync(ct),
            OrdersCount = await ctx.Orders.AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            RevenueTotal = await ctx.Orders.AsNoTracking().Where(x => !x.IsDeleted).SumAsync(x => x.TotalAmount, ct),
            ProductsCount = await ctx.Products.AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            FitnessPlansCount = await ctx.FitnessPlans.AsNoTracking().CountAsync(ct),
            BlogPostsCount = await ctx.BlogPosts.AsNoTracking().CountAsync(x => !x.IsDeleted, ct),
            RevenueByMonth = revenueByMonth
        };
    }
}
