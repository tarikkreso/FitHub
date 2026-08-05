namespace FitHub.Application.Modules.Admin.Workflows.Commands.ToggleStatus;

/// <summary>Flips the workflow between active and paused. Returns the new state.</summary>
public sealed class ToggleWorkflowStatusCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<ToggleWorkflowStatusCommand, bool>
{
    public async Task<bool> Handle(ToggleWorkflowStatusCommand request, CancellationToken ct)
    {
        var entity = await ctx.Workflows.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Workflow with ID {request.Id} was not found.");

        entity.IsActive = !entity.IsActive;
        entity.ModifiedAtUtc = clock.GetUtcNow().UtcDateTime;

        await ctx.SaveChangesAsync(ct);

        return entity.IsActive;
    }
}
