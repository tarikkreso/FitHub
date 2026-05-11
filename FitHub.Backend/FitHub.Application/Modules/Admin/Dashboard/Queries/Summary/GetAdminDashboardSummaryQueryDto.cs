namespace FitHub.Application.Modules.Admin.Dashboard.Queries.Summary;

public sealed class GetAdminDashboardSummaryQueryDto
{
    public int UsersCount { get; init; }
    public int OrdersCount { get; init; }
    public decimal RevenueTotal { get; init; }
    public int ProductsCount { get; init; }
    public int FitnessPlansCount { get; init; }
    public int BlogPostsCount { get; init; }
    public IReadOnlyList<AdminRevenuePointDto> RevenueByMonth { get; init; } = [];
}

public sealed class AdminRevenuePointDto
{
    public string Month { get; init; } = string.Empty;
    public decimal Revenue { get; init; }
}
