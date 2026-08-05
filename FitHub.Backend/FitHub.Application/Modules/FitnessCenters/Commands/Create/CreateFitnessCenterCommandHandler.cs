namespace FitHub.Application.Modules.FitnessCenters.Commands.Create;

public sealed class CreateFitnessCenterCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateFitnessCenterCommand, int>
{
    public async Task<int> Handle(CreateFitnessCenterCommand request, CancellationToken ct)
    {
        var center = new FitHub.Domain.Entities.Identity.FitnessCenters
        {
            CenterID = 0,
            Name = request.Name.Trim(),
            Location = string.IsNullOrWhiteSpace(request.Location) ? null : request.Location.Trim(),
            Capacity = request.Capacity,
            IsActive = request.IsActive,
            IsDeleted = false
        };

        ctx.FitnessCenters.Add(center);
        await ctx.SaveChangesAsync(ct);
        return center.CenterID;
    }
}
