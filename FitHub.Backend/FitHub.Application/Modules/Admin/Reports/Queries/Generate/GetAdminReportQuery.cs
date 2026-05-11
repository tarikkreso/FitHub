namespace FitHub.Application.Modules.Admin.Reports.Queries.Generate;

public sealed class GetAdminReportQuery : IRequest<GetAdminReportQueryDto>
{
    public string ReportType { get; init; } = "sales";
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public int? UserId { get; init; }
    public int? FitnessPlanId { get; init; }
    public int? CenterId { get; init; }
}
