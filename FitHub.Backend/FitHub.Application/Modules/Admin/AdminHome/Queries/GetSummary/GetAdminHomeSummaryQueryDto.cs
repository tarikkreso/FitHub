namespace FitHub.Application.Modules.Admin.AdminHome.Queries.GetSummary;

public sealed class GetAdminHomeSummaryQueryDto
{
    public string UserName { get; init; } = string.Empty;
    public string? CenterName { get; init; }
    public int ActivePlans { get; init; }
    public int Members { get; init; }
    public int Staff { get; init; }
    public int OrdersToday { get; init; }
    public decimal RevenueThisMonth { get; init; }
    public int PendingOrders { get; init; }
    public int NewReviews { get; init; }
    public List<RecentOrderDto> RecentOrders { get; init; } = [];
    public List<RecentPlanDto> RecentPlans { get; init; } = [];
}

public sealed class RecentOrderDto
{
    public int OrderID { get; init; }
    public string Customer { get; init; } = string.Empty;
    public decimal TotalAmount { get; init; }
    public string Status { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}

public sealed class RecentPlanDto
{
    public int PlanID { get; init; }
    public string Title { get; init; } = string.Empty;
    public float Price { get; init; }
    public DateTime CreatedAtUtc { get; init; }
}
