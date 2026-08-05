using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Admin.System.Processes;
using Microsoft.Extensions.Configuration;

namespace FitHub.Infrastructure.Common.Processes;

/// <summary>
/// Triggers a real database backup and reports the resulting file. The SQL-Server-specific
/// work lives behind <see cref="IDatabaseBackupService"/>, so this class only resolves the
/// target folder and formats the result — it depends on no EF Core or SQL Server types.
/// </summary>
public sealed class DatabaseBackupProcessWorker(
    IDatabaseBackupService backupService,
    IConfiguration configuration) : ISystemProcessWorker
{
    public string Key => "database-backup";

    public async Task<string> ExecuteAsync(CancellationToken ct)
    {
        var folder = ResolveBackupFolder();
        var result = await backupService.CreateBackupAsync(folder, ct);

        var sizeInfo = result.SizeBytes.HasValue
            ? $" ({result.SizeBytes.Value / 1024 / 1024} MB)"
            : string.Empty;

        return $"Database backup created: {result.FileName}{sizeInfo}.";
    }

    private string ResolveBackupFolder()
    {
        var configured = configuration["Backup:Folder"];
        if (!string.IsNullOrWhiteSpace(configured))
            return Path.GetFullPath(configured);

        // Default to the repository-level db-backups folder.
        return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "..", "db-backups"));
    }
}
