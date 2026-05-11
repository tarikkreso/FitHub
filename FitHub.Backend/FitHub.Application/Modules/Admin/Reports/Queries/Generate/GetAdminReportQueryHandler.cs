namespace FitHub.Application.Modules.Admin.Reports.Queries.Generate;

public sealed class GetAdminReportQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetAdminReportQuery, GetAdminReportQueryDto>
{
    public async Task<GetAdminReportQueryDto> Handle(GetAdminReportQuery request, CancellationToken ct)
    {
        var start = request.StartDate?.Date;
        var endExclusive = request.EndDate?.Date.AddDays(1);

        if (request.ReportType == "plans")
            return await BuildPlansReport(request, ct);

        var orders = ctx.Orders.AsNoTracking().Where(x => !x.IsDeleted);
        if (start.HasValue)
            orders = orders.Where(x => x.CreatedAt >= start.Value);
        if (endExclusive.HasValue)
            orders = orders.Where(x => x.CreatedAt < endExclusive.Value);
        if (request.UserId.HasValue)
            orders = orders.Where(x => x.UserID == request.UserId.Value);
        if (request.CenterId.HasValue)
            orders = orders.Where(x => x.CenterID == request.CenterId.Value);

        var items = await orders
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => new
            {
                x.OrderID,
                x.CreatedAt,
                x.TotalAmount,
                x.Status,
                Customer = x.FirstName + " " + x.LastName,
                Center = x.Center.Name
            })
            .ToListAsync(ct);

        return new GetAdminReportQueryDto
        {
            Title = "Sales & Revenue Report",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RecordsCount = items.Count,
            RevenueTotal = items.Sum(x => x.TotalAmount),
            Headers = ["Order ID", "Date", "Customer", "Center", "Amount", "Status"],
            Rows = items.Select(x => (IReadOnlyList<string>)
            [
                x.OrderID.ToString(),
                x.CreatedAt.ToString("dd.MM.yyyy"),
                x.Customer,
                x.Center,
                x.TotalAmount.ToString("0.00") + " BAM",
                x.Status
            ]).ToList()
        };
    }

    private async Task<GetAdminReportQueryDto> BuildPlansReport(GetAdminReportQuery request, CancellationToken ct)
    {
        var plans = ctx.FitnessPlans.AsNoTracking();
        if (request.FitnessPlanId.HasValue)
            plans = plans.Where(x => x.PlanID == request.FitnessPlanId.Value);
        if (request.CenterId.HasValue)
            plans = plans.Where(x => x.CenterID == request.CenterId.Value);

        var items = await plans
            .OrderBy(x => x.Title)
            .Select(x => new
            {
                x.PlanID,
                x.Title,
                x.Price,
                x.DurationInWeeks,
                Center = x.Center.Name
            })
            .ToListAsync(ct);

        return new GetAdminReportQueryDto
        {
            Title = "Fitness Plans Report",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RecordsCount = items.Count,
            RevenueTotal = (decimal)items.Sum(x => x.Price),
            Headers = ["Plan ID", "Title", "Center", "Price", "Duration"],
            Rows = items.Select(x => (IReadOnlyList<string>)
            [
                x.PlanID.ToString(),
                x.Title,
                x.Center,
                x.Price.ToString("0.00") + " BAM",
                x.DurationInWeeks?.ToString() ?? "-"
            ]).ToList()
        };
    }
}
