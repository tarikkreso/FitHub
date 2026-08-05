using FitHub.Application.Abstractions;
using FitHub.Infrastructure.Database;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace FitHub.Infrastructure.Common;

/// <summary>
/// SQL Server implementation of <see cref="IDatabaseBackupService"/>. This is the one
/// place in the codebase that needs the concrete <see cref="DatabaseContext"/> and
/// SQL-Server-specific syntax (<c>BACKUP DATABASE</c> has no portable EF Core equivalent).
/// </summary>
public sealed class SqlServerDatabaseBackupService(DatabaseContext ctx, ILogger<SqlServerDatabaseBackupService> logger)
    : IDatabaseBackupService
{
    public async Task<DatabaseBackupResult> CreateBackupAsync(string folder, CancellationToken ct)
    {
        // Best-effort: this process may not be able to see (or create) the target folder
        // when the database engine runs on a different host — that's fine, the BACKUP
        // DATABASE statement below will fail with a clear SQL error in that case instead.
        try
        {
            Directory.CreateDirectory(folder);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Could not create backup folder {Folder} from this process; continuing " +
                "in case the database engine can still reach it.", folder);
        }

        var databaseName = ctx.Database.GetDbConnection().Database;
        if (string.IsNullOrWhiteSpace(databaseName))
            throw new InvalidOperationException("Could not determine the database name for the backup.");

        var fileName = $"{databaseName}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.bak";
        var fullPath = Path.Combine(folder, fileName);

        var sql = "BACKUP DATABASE [" + databaseName + "] TO DISK = @path WITH INIT, FORMAT, NAME = @name";

        await ctx.Database.ExecuteSqlRawAsync(
            sql,
            [
                new SqlParameter("@path", fullPath),
                new SqlParameter("@name", $"{databaseName} full backup")
            ],
            ct);

        // Only meaningful when this process shares a filesystem with the database engine.
        long? sizeBytes = File.Exists(fullPath) ? new FileInfo(fullPath).Length : null;

        logger.LogInformation("Database backup written to {BackupPath}.", fullPath);

        return new DatabaseBackupResult(databaseName, fileName, fullPath, sizeBytes);
    }
}
