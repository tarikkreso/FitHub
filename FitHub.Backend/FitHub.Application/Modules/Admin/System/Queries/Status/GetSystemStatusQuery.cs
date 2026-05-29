namespace FitHub.Application.Modules.Admin.System.Queries.Status;

public sealed record GetSystemStatusQuery : IRequest<SystemStatusDto>;

public sealed record SystemStatusDto(
    string EnvironmentName,
    DateTime ServerTimeUtc,
    bool DatabaseReachable,
    int UsersCount,
    int OrdersCount,
    LatestAuditDto? LatestAudit);

public sealed record LatestAuditDto(
    int Id,
    string Type,
    string? Content,
    DateTime DateTimeUtc);
