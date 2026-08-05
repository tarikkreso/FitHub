namespace FitHub.Application.Abstractions;

public sealed record DatabaseBackupResult(string DatabaseName, string FileName, string FullPath, long? SizeBytes);

/// <summary>
/// Creates a database backup. Isolated behind an interface (rather than exposing the
/// EF Core / SQL Server specifics it needs directly to callers) so consumers like
/// <c>DatabaseBackupProcessWorker</c> stay testable with a mock instead of a real database.
/// </summary>
public interface IDatabaseBackupService
{
    /// <summary>
    /// Runs a full backup into <paramref name="folder"/>.
    /// </summary>
    /// <remarks>
    /// The backup command executes on the database engine's own host, not this process.
    /// <paramref name="folder"/> must be a path the database engine itself can write to —
    /// on a typical local dev setup (API and SQL Server on the same machine) any writable
    /// local path works, but in any deployment where the database runs on a different
    /// host/container, this must be a path shared with (or local to) that host, e.g. a UNC
    /// share the SQL Server service account can reach.
    /// </remarks>
    Task<DatabaseBackupResult> CreateBackupAsync(string folder, CancellationToken ct);
}
