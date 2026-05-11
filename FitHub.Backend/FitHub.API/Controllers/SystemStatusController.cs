using FitHub.Application.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace FitHub.API.Controllers;

[ApiController]
[Route("api/admin/system")]
[Authorize(Roles = "Admin")]
public sealed class SystemStatusController(IAppDbContext ctx, IWebHostEnvironment env) : ControllerBase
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
}

public sealed record SystemStatusDto(
    string EnvironmentName,
    DateTime ServerTimeUtc,
    bool DatabaseReachable,
    int UsersCount,
    int OrdersCount,
    AuditSummaryDto? LatestAudit);

public sealed record AuditSummaryDto(int Id, string Type, string? Content, DateTime DateTimeUtc);
