namespace FitHub.Application.Modules.Admin.System.Processes;

/// <summary>
/// Does the actual work behind a background system process. One implementation per
/// process key; the scheduler resolves the matching worker and records its result.
/// </summary>
public interface ISystemProcessWorker
{
    /// <summary>Process key this worker handles (matches <see cref="SystemProcessDto.Key"/>).</summary>
    string Key { get; }

    /// <summary>
    /// Performs the work and returns a human-readable summary of what was done,
    /// which is stored on the process state and in the audit log.
    /// </summary>
    Task<string> ExecuteAsync(CancellationToken ct);
}
