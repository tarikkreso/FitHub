namespace FitHub.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQueryHandler(IAppDbContext ctx)
    : IRequestHandler<ListProductsQuery, PageResult<ListProductsQueryDto>>
{
    public async Task<PageResult<ListProductsQueryDto>> Handle(ListProductsQuery request, CancellationToken ct)
    {
        var query = ctx.Products.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var pattern = SearchPattern.Contains(request.Search);
            query = query.Where(x => EF.Functions.Like(x.Name, pattern, @"\"));
        }

        var projected = query
            .OrderBy(x => x.Name)
            .Select(x => new ListProductsQueryDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Price = x.Price,
                StockQuantity = x.StockQuantity,
                CategoryName = x.Category != null ? x.Category.Name : string.Empty,
                IsEnabled = x.IsEnabled
            });

        return await PageResult<ListProductsQueryDto>.FromQueryableAsync(projected, request.Paging, ct);
    }
}
