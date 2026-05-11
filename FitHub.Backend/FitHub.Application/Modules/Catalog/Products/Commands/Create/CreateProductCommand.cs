namespace FitHub.Application.Modules.Catalog.Products.Commands.Create;

public sealed class CreateProductCommand : IRequest<int>
{
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int CategoryId { get; init; }
    public int StockQuantity { get; init; }
}
