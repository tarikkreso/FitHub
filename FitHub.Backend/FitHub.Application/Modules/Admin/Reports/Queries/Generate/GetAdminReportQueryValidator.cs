namespace FitHub.Application.Modules.Admin.Reports.Queries.Generate;

public sealed class GetAdminReportQueryValidator : AbstractValidator<GetAdminReportQuery>
{
    public GetAdminReportQueryValidator()
    {
        RuleFor(x => x.ReportType).NotEmpty().Must(x => x is "sales" or "plans" or "users")
            .WithMessage("ReportType must be 'sales', 'plans', or 'users'.");
        RuleFor(x => x.EndDate)
            .GreaterThanOrEqualTo(x => x.StartDate)
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
    }
}
