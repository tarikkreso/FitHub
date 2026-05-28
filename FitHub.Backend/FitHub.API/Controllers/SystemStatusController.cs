using FitHub.Application.Abstractions;
using FitHub.API.Services;
using Microsoft.EntityFrameworkCore;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/system")]
[Authorize(Roles = "Admin")]
public sealed class SystemStatusController(
    IAppDbContext ctx,
    IWebHostEnvironment env,
    IAppCurrentUser currentUser,
    SystemProcessScheduler processScheduler) : ControllerBase
{
    [HttpGet("status")]
    public async Task<ActionResult<SystemStatusDto>> Status(CancellationToken ct)
    {
        var canReadDatabase = true;
        try
        {
            _ = await ctx.Users.AsNoTracking().CountAsync(ct);
        }
        catch
        {
            canReadDatabase = false;
        }

        var latestAudit = await ctx.AuditLog
            .AsNoTracking()
            .OrderByDescending(x => x.DatumVrijemeUTC)
            .Select(x => new AuditSummaryDto(x.LogID, x.Type, x.Content, x.DatumVrijemeUTC))
            .FirstOrDefaultAsync(ct);

        return Ok(new SystemStatusDto(
            EnvironmentName: env.EnvironmentName,
            ServerTimeUtc: DateTime.UtcNow,
            DatabaseReachable: canReadDatabase,
            UsersCount: canReadDatabase ? await ctx.Users.AsNoTracking().CountAsync(ct) : 0,
            OrdersCount: canReadDatabase ? await ctx.Orders.AsNoTracking().CountAsync(x => !x.IsDeleted, ct) : 0,
            LatestAudit: latestAudit));
    }

    [HttpGet("processes")]
    public ActionResult<IReadOnlyList<SystemProcessDto>> Processes()
    {
        return Ok(processScheduler.GetProcesses());
    }

    [HttpPost("processes/{key}/trigger")]
    public async Task<ActionResult<SystemProcessTriggerResultDto>> TriggerProcess(string key, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        if (userId is null)
            return Unauthorized();

        var centerId = currentUser.CenterId
            ?? await ctx.Users.AsNoTracking()
                .Where(x => x.UserID == userId.Value)
                .Select(x => (int?)x.CenterID)
                .FirstOrDefaultAsync(ct)
            ?? await ctx.FitnessCenters.AsNoTracking()
                .Where(x => !x.IsDeleted)
                .OrderBy(x => x.CenterID)
                .Select(x => (int?)x.CenterID)
                .FirstOrDefaultAsync(ct);

        if (centerId is null)
            return BadRequest("No active fitness center is available for audit logging.");

        var result = await processScheduler.TriggerAsync(key, userId.Value, centerId.Value, ct);
        return result is null ? NotFound("System process is not registered.") : Ok(result);
    }
}

public sealed record SystemStatusDto(
    string EnvironmentName,
    DateTime ServerTimeUtc,
    bool DatabaseReachable,
    int UsersCount,
    int OrdersCount,
    AuditSummaryDto? LatestAudit);

public sealed record AuditSummaryDto(int Id, string Type, string? Content, DateTime DateTimeUtc);
