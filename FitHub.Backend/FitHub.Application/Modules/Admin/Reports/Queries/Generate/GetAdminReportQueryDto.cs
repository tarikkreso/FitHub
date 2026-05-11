namespace FitHub.Application.Modules.Admin.Reports.Queries.Generate;

public sealed class GetAdminReportQueryDto
{
    public string Title { get; init; } = string.Empty;
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public int RecordsCount { get; init; }
    public decimal RevenueTotal { get; init; }
    public IReadOnlyList<string> Headers { get; init; } = [];
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; init; } = [];
}
