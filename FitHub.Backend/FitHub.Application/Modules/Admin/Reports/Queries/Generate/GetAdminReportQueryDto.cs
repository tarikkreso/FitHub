namespace FitHub.Application.Modules.Admin.Reports.Queries.Generate;

public sealed class GetAdminReportQueryDto
{
    public string Title { get; init; } = string.Empty;
    public DateTime? StartDate { get; init; }
    public DateTime? EndDate { get; init; }
    public int RecordsCount { get; init; }

    /// <summary>
    /// Neutral, per-report-type summary metric (e.g. "Revenue" for sales,
    /// "Average price" for plans). Null when a report has no meaningful single figure,
    /// so the client never prints a financial total for non-financial data.
    /// </summary>
    public string? SummaryLabel { get; init; }

    /// <summary>Preformatted value matching <see cref="SummaryLabel"/>, or null.</summary>
    public string? SummaryValue { get; init; }
    public IReadOnlyList<string> Headers { get; init; } = [];
    public IReadOnlyList<IReadOnlyList<string>> Rows { get; init; } = [];
}
