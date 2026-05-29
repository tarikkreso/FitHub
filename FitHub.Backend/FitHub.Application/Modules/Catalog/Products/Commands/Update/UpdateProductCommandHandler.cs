namespace FitHub.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommandHandler(IAppDbContext ctx)
    : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var product = await ctx.Products.FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Product with ID {request.Id} was not found.");

        var categoryExists = await ctx.ProductCategories.AnyAsync(x => x.Id == request.CategoryId, ct);
        if (!categoryExists)
            throw new MarketNotFoundException($"Product category with ID {request.CategoryId} was not found.");

        product.Name = request.Name.Trim();
        product.Description = request.Description;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        product.StockQuantity = request.StockQuantity;
        product.IsEnabled = request.IsEnabled;

        await ctx.SaveChangesAsync(ct);
    }
}
