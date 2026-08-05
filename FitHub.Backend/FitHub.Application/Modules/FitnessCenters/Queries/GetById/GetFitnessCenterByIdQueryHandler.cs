namespace FitHub.Application.Modules.FitnessCenters.Queries.GetById;

public sealed class GetFitnessCenterByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetFitnessCenterByIdQuery, GetFitnessCenterByIdQueryDto>
{
    public async Task<GetFitnessCenterByIdQueryDto> Handle(GetFitnessCenterByIdQuery request, CancellationToken ct)
    {
        return await ctx.FitnessCenters
            .AsNoTracking()
            .Where(x => x.CenterID == request.Id && !x.IsDeleted)
            .Select(x => new GetFitnessCenterByIdQueryDto
            {
                Id = x.CenterID,
                Name = x.Name,
                Location = x.Location,
                Capacity = x.Capacity,
                IsActive = x.IsActive
            })
            .FirstOrDefaultAsync(ct)
            ?? throw new MarketNotFoundException($"Fitness center with ID {request.Id} was not found.");
    }
}
