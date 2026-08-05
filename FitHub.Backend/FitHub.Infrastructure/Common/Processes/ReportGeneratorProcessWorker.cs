using System.Text;
using FitHub.Application.Modules.Admin.Reports.Queries.Generate;
using FitHub.Application.Modules.Admin.System.Processes;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FitHub.Infrastructure.Common.Processes;

/// <summary>
/// Runs the same report queries the admin UI uses and writes each result to a CSV
/// file on disk, so the generated datasets can be inspected after the process runs.
/// </summary>
public sealed class ReportGeneratorProcessWorker(
    ISender sender,
    IConfiguration configuration,
    ILogger<ReportGeneratorProcessWorker> logger) : ISystemProcessWorker
{
    private static readonly string[] ReportTypes = ["sales", "plans", "users"];

    public string Key => "report-generator";

    public async Task<string> ExecuteAsync(CancellationToken ct)
    {
        var folder = ResolveReportsFolder();
        Directory.CreateDirectory(folder);

        var timestamp = DateTime.UtcNow;
        var written = new List<string>();

        foreach (var reportType in ReportTypes)
        {
            var report = await sender.Send(new GetAdminReportQuery { ReportType = reportType }, ct);

            var fileName = $"{reportType}-report_{timestamp:yyyyMMdd_HHmmss}.csv";
            var fullPath = Path.Combine(folder, fileName);

            await File.WriteAllTextAsync(fullPath, BuildCsv(report), Encoding.UTF8, ct);

            written.Add($"{fileName} ({report.RecordsCount} rows)");
            logger.LogInformation("Generated {ReportType} report at {Path}.", reportType, fullPath);
        }

        return $"Generated {written.Count} report file(s): {string.Join(", ", written)}.";
    }

    private static string BuildCsv(GetAdminReportQueryDto report)
    {
        var builder = new StringBuilder();
        builder.AppendLine(report.Title);

        if (!string.IsNullOrWhiteSpace(report.SummaryLabel))
            builder.AppendLine($"{report.SummaryLabel},{report.SummaryValue}");

        builder.AppendLine(string.Join(',', report.Headers.Select(Escape)));
        foreach (var row in report.Rows)
            builder.AppendLine(string.Join(',', row.Select(Escape)));

        return builder.ToString();
    }

    private static string Escape(string value)
    {
        if (value.Contains(',') || value.Contains('"') || value.Contains('\n'))
            return $"\"{value.Replace("\"", "\"\"")}\"";

        return value;
    }

    private string ResolveReportsFolder()
    {
        var configured = configuration["Reports:Folder"];
        return string.IsNullOrWhiteSpace(configured)
            ? Path.Combine(AppContext.BaseDirectory, "generated-reports")
            : Path.GetFullPath(configured);
    }
}
