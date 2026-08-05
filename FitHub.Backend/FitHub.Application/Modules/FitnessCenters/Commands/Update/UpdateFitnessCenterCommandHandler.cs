namespace FitHub.Application.Modules.FitnessCenters.Commands.Update;

public sealed class UpdateFitnessCenterCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateFitnessCenterCommand>
{
    public async Task Handle(UpdateFitnessCenterCommand request, CancellationToken ct)
    {
        var center = await ctx.FitnessCenters.FirstOrDefaultAsync(x => x.CenterID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Fitness center with ID {request.Id} was not found.");

        center.Name = request.Name.Trim();
        center.Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim();
        center.Capacity = request.Capacity;
        center.IsActive = request.IsActive;

        await ctx.SaveChangesAsync(ct);
    }
}
