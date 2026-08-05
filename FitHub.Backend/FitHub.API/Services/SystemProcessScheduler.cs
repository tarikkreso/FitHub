using System.Collections.Concurrent;
using FitHub.Application.Abstractions;
using FitHub.Application.Modules.Admin.System.Processes;
using FitHub.Domain.Entities.Audit;
using Microsoft.EntityFrameworkCore;

namespace FitHub.API.Services;

public sealed class SystemProcessScheduler(IServiceScopeFactory scopeFactory, ILogger<SystemProcessScheduler> logger)
    : BackgroundService, ISystemProcessScheduler
{
    private static readonly TimeSpan SchedulerInterval = TimeSpan.FromMinutes(10);

    private readonly ConcurrentDictionary<string, SystemProcessState> _states = new(
        ProcessDefinitions.All.Select(process => new KeyValuePair<string, SystemProcessState>(
            process.Key,
            new SystemProcessState(process.Key, process.Name, process.Category, process.Description, "Idle", null, DateTime.UtcNow.Add(SchedulerInterval), 0, "Scheduler registry"))));

    public IReadOnlyList<SystemProcessDto> GetProcesses()
    {
        var checkedAt = DateTime.UtcNow;
        return _states.Values
            .OrderBy(x => x.Name)
            .Select(x => new SystemProcessDto(
                x.Key,
                x.Name,
                x.Category,
                x.Status,
                x.LastRunUtc,
                x.NextRunUtc,
                x.Details,
                x.Source,
                x.RunCount,
                IsScheduled: true,
                checkedAt))
            .ToList();
    }

    public async Task<SystemProcessTriggerResultDto?> TriggerAsync(string key, int? userId, int? centerId, CancellationToken ct)
    {
        if (!_states.TryGetValue(key, out var state))
            return null;

        await ExecuteProcessAsync(state, "Manual trigger", userId, centerId, ct);
        return new SystemProcessTriggerResultDto(state.Key, state.Name, state.Status, state.LastRunUtc ?? DateTime.UtcNow);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Delay(TimeSpan.FromSeconds(20), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            foreach (var state in _states.Values.Where(x => x.NextRunUtc <= DateTime.UtcNow))
            {
                await ExecuteProcessAsync(state, "Scheduled run", null, null, stoppingToken);
            }

            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task ExecuteProcessAsync(SystemProcessState state, string reason, int? userId, int? centerId, CancellationToken ct)
    {
        state.Status = "Running";
        state.Source = reason;
        state.Details = $"{reason} started for {state.Name}.";

        try
        {
            var outcome = await RunWorkerAsync(state, ct);

            var now = DateTime.UtcNow;
            state.Status = "Success";
            state.LastRunUtc = now;
            state.NextRunUtc = now.Add(SchedulerInterval);
            state.RunCount++;
            state.Source = reason;
            state.Details = outcome;

            await WriteAuditAsync(state, reason, outcome, userId, centerId, ct);
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            state.Status = "Failed";
            state.Details = ex.Message;
            state.NextRunUtc = DateTime.UtcNow.Add(TimeSpan.FromMinutes(2));
            logger.LogError(ex, "System process {ProcessKey} failed.", state.Key);
        }
    }

    /// <summary>
    /// Resolves the worker registered for this process key and runs the real work.
    /// </summary>
    private async Task<string> RunWorkerAsync(SystemProcessState state, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();

        var worker = scope.ServiceProvider
            .GetServices<ISystemProcessWorker>()
            .FirstOrDefault(x => string.Equals(x.Key, state.Key, StringComparison.OrdinalIgnoreCase));

        if (worker is null)
            throw new InvalidOperationException($"No worker is registered for system process '{state.Key}'.");

        return await worker.ExecuteAsync(ct);
    }

    private async Task WriteAuditAsync(SystemProcessState state, string reason, string outcome, int? requestedUserId, int? requestedCenterId, CancellationToken ct)
    {
        await using var scope = scopeFactory.CreateAsyncScope();
        var ctx = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        var user = requestedUserId.HasValue
            ? await ctx.Users.AsNoTracking()
                .Where(x => x.UserID == requestedUserId.Value && !x.IsDeleted)
                .Select(x => new { x.UserID, x.CenterID })
                .FirstOrDefaultAsync(ct)
            : await ctx.Users.AsNoTracking()
                .Where(x => !x.IsDeleted && x.RoleID == 3)
                .OrderBy(x => x.UserID)
                .Select(x => new { x.UserID, x.CenterID })
                .FirstOrDefaultAsync(ct);

        var userId = user?.UserID;
        var centerId = requestedCenterId ?? user?.CenterID;

        if (userId is null || centerId is null)
            return;

        ctx.AuditLog.Add(new AuditLog
        {
            LogID = 0,
            Type = $"SystemProcess:{state.Key}",
            Content = $"{reason} completed for {state.Name}. Run #{state.RunCount}. {outcome}",
            DatumVrijemeUTC = state.LastRunUtc ?? DateTime.UtcNow,
            UserID = userId.Value,
            CenterID = centerId.Value,
            User = null!,
            FitnessCenter = null!
        });

        await ctx.SaveChangesAsync(ct);
    }
}

public static class ProcessDefinitions
{
    public static readonly SystemProcessDefinition[] All =
    [
        new("email-queue", "Email Queue", "Email sending", "Processes notification and system emails."),
        new("database-backup", "Database Backup", "Backup", "Creates scheduled database backup snapshots."),
        new("report-generator", "Report Generator", "Reporting", "Builds analytics and PDF report datasets."),
        new("media-optimizer", "Media Optimizer", "Media", "Optimizes uploaded images and media metadata.")
    ];
}

public sealed class SystemProcessState(
    string key,
    string name,
    string category,
    string details,
    string status,
    DateTime? lastRunUtc,
    DateTime nextRunUtc,
    int runCount,
    string source)
{
    public string Key { get; } = key;
    public string Name { get; } = name;
    public string Category { get; } = category;
    public string Details { get; set; } = details;
    public string Status { get; set; } = status;
    public DateTime? LastRunUtc { get; set; } = lastRunUtc;
    public DateTime NextRunUtc { get; set; } = nextRunUtc;
    public int RunCount { get; set; } = runCount;
    public string Source { get; set; } = source;
}

public sealed record SystemProcessDefinition(string Key, string Name, string Category, string Description);
