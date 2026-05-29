namespace FitHub.Application.Modules.Catalog.Products.Commands.Delete;

public sealed class DeleteProductCommandHandler(IAppDbContext ctx)
    : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await ctx.Products.FirstOrDefaultAsync(x => x.Id == request.Id, ct)
            ?? throw new MarketNotFoundException($"Product with ID {request.Id} was not found.");

        product.IsDeleted = true;
        product.IsEnabled = false;
        await ctx.SaveChangesAsync(ct);
    }
}
