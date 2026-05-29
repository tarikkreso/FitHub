namespace FitHub.Application.Modules.Catalog.Products.Queries.GetById;

public sealed class GetProductByIdQueryHandler(IAppDbContext ctx)
    : IRequestHandler<GetProductByIdQuery, GetProductByIdQueryDto>
{
    public async Task<GetProductByIdQueryDto> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var product = await ctx.Products
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
            .Select(x => new GetProductByIdQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                StockQuantity = x.StockQuantity,
                CategoryId = x.CategoryId,
                CategoryName = x.Category != null ? x.Category.Name : string.Empty,
                IsEnabled = x.IsEnabled
            })
            .FirstOrDefaultAsync(ct);

        return product ?? throw new MarketNotFoundException($"Product with ID {request.Id} was not found.");
    }
}
