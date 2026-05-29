using FitHub.Domain.Entities.Catalog;

namespace FitHub.Application.Modules.Catalog.Products.Commands.Create;

public sealed class CreateProductCommandHandler(IAppDbContext ctx)
    : IRequestHandler<CreateProductCommand, int>
{
    public async Task<int> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var categoryExists = await ctx.ProductCategories.AnyAsync(x => x.Id == request.CategoryId, ct);
        if (!categoryExists)
            throw new MarketNotFoundException($"Product category with ID {request.CategoryId} was not found.");

        var product = new ProductEntity
        {
            Name = request.Name.Trim(),
            Description = request.Description,
            Price = request.Price,
            CategoryId = request.CategoryId,
            StockQuantity = request.StockQuantity,
            IsEnabled = true
        };

        ctx.Products.Add(product);
        await ctx.SaveChangesAsync(ct);
        return product.Id;
    }
}
