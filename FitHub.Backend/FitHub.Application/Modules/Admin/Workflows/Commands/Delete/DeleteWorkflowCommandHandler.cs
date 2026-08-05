namespace FitHub.Application.Modules.Admin.Workflows.Commands.Delete;

public sealed class DeleteWorkflowCommandHandler(IAppDbContext ctx, TimeProvider clock)
    : IRequestHandler<DeleteWorkflowCommand, Unit>
{
    public async Task<Unit> Handle(DeleteWorkflowCommand request, CancellationToken ct)
    {
        var entity = await ctx.Workflows.FirstOrDefaultAsync(x => x.Id == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Workflow with ID {request.Id} was not found.");

        entity.IsDeleted = true;
        entity.ModifiedAtUtc = clock.GetUtcNow().UtcDateTime;

        await ctx.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
