namespace FitHub.Application.Modules.FitnessCenters.Commands.Delete;

public sealed class DeleteFitnessCenterCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteFitnessCenterCommand>
{
    public async Task Handle(DeleteFitnessCenterCommand request, CancellationToken ct)
    {
        var center = await ctx.FitnessCenters.FirstOrDefaultAsync(x => x.CenterID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Fitness center with ID {request.Id} was not found.");

        center.IsDeleted = true;
        await ctx.SaveChangesAsync(ct);
    }
}
