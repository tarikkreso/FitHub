using Microsoft.Extensions.Hosting;

namespace FitHub.Application.Modules.Admin.System.Queries.Status;

public sealed class GetSystemStatusQueryHandler(IAppDbContext ctx, IHostEnvironment env)
    : IRequestHandler<GetSystemStatusQuery, SystemStatusDto>
{
    public async Task<SystemStatusDto> Handle(GetSystemStatusQuery request, CancellationToken ct)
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

        var latestAudit = canReadDatabase
            ? await ctx.AuditLog.AsNoTracking()
                .OrderByDescending(x => x.DatumVrijemeUTC)
                .Select(x => new LatestAuditDto(x.LogID, x.Type, x.Content, x.DatumVrijemeUTC))
                .FirstOrDefaultAsync(ct)
            : null;

        return new SystemStatusDto(
            env.EnvironmentName,
            DateTime.UtcNow,
            canReadDatabase,
            canReadDatabase ? await ctx.Users.AsNoTracking().CountAsync(x => !x.IsDeleted, ct) : 0,
            canReadDatabase ? await ctx.Orders.AsNoTracking().CountAsync(x => !x.IsDeleted, ct) : 0,
            latestAudit);
    }
}
