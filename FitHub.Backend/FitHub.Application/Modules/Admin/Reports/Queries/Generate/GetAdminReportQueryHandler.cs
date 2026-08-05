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

        if (request.ReportType == "users")
            return await BuildUsersReport(request, ct);

        // Sales revenue counts settled payments only — see OrderStatuses.RevenueRecognized.
        var orders = ctx.Orders.AsNoTracking()
            .Where(x => !x.IsDeleted && OrderStatuses.RevenueRecognized.Contains(x.Status));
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
            SummaryLabel = "Revenue (paid & completed)",
            SummaryValue = items.Sum(x => x.TotalAmount).ToString("0.00") + " BAM",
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
            // Catalog prices are not earned revenue, so this reports the average price instead.
            SummaryLabel = "Average price",
            SummaryValue = items.Count > 0
                ? ((decimal)items.Average(x => x.Price)).ToString("0.00") + " BAM"
                : "-",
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

    private async Task<GetAdminReportQueryDto> BuildUsersReport(GetAdminReportQuery request, CancellationToken ct)
    {
        var start = request.StartDate?.Date;
        var endExclusive = request.EndDate?.Date.AddDays(1);

        var users = ctx.Users.AsNoTracking().Where(x => !x.IsDeleted && x.RoleID != 3);
        if (request.UserId.HasValue)
            users = users.Where(x => x.UserID == request.UserId.Value);
        if (request.CenterId.HasValue)
            users = users.Where(x => x.CenterID == request.CenterId.Value);

        var items = await users
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new
            {
                x.UserID,
                FullName = x.Name + " " + x.Surname,
                x.Email,
                Center = x.FitnessCenter.Name,
                Enrollments = ctx.Enrollments.Count(e =>
                    !e.IsDeleted &&
                    e.UserID == x.UserID &&
                    (!start.HasValue || e.StartedAt >= start.Value) &&
                    (!endExclusive.HasValue || e.StartedAt < endExclusive.Value)),
                ActiveEnrollments = ctx.Enrollments.Count(e =>
                    !e.IsDeleted &&
                    e.UserID == x.UserID &&
                    e.Status == "Active" &&
                    (!start.HasValue || e.StartedAt >= start.Value) &&
                    (!endExclusive.HasValue || e.StartedAt < endExclusive.Value)),
                CompletedEnrollments = ctx.Enrollments.Count(e =>
                    !e.IsDeleted &&
                    e.UserID == x.UserID &&
                    e.Status == "Completed" &&
                    (!start.HasValue || e.StartedAt >= start.Value) &&
                    (!endExclusive.HasValue || e.StartedAt < endExclusive.Value)),
                LastActivityAt = ctx.Enrollments
                    .Where(e => !e.IsDeleted && e.UserID == x.UserID)
                    .OrderByDescending(e => e.LastActivityAt ?? e.StartedAt)
                    .Select(e => (DateTime?)(e.LastActivityAt ?? e.StartedAt))
                    .FirstOrDefault()
            })
            .ToListAsync(ct);

        return new GetAdminReportQueryDto
        {
            Title = "User Attendance & Activity Report",
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            RecordsCount = items.Count,
            // Attendance data carries no financial figure.
            SummaryLabel = "Total enrollments",
            SummaryValue = items.Sum(x => x.Enrollments).ToString(),
            Headers = ["User ID", "Name", "Email", "Center", "Enrollments", "Active", "Completed", "Last Activity"],
            Rows = items.Select(x => (IReadOnlyList<string>)
            [
                x.UserID.ToString(),
                x.FullName,
                x.Email,
                x.Center,
                x.Enrollments.ToString(),
                x.ActiveEnrollments.ToString(),
                x.CompletedEnrollments.ToString(),
                x.LastActivityAt.HasValue ? x.LastActivityAt.Value.ToString("dd.MM.yyyy") : "-"
            ]).ToList()
        };
    }
}
