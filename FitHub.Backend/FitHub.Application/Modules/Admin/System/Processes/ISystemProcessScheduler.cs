namespace FitHub.Application.Modules.Admin.System.Processes;

public interface ISystemProcessScheduler
{
    IReadOnlyList<SystemProcessDto> GetProcesses();
    Task<SystemProcessTriggerResultDto?> TriggerAsync(string key, int? userId, int? centerId, CancellationToken ct);
}

public sealed record SystemProcessDto(
    string Key,
    string Name,
    string Category,
    string Status,
    DateTime? LastRunUtc,
    DateTime? NextRunUtc,
    string Details,
    string Source,
    int RunCount,
    bool IsScheduled,
    DateTime CheckedAtUtc);

public sealed record SystemProcessTriggerResultDto(
    string Key,
    string Name,
    string Status,
    DateTime RequestedAtUtc);
