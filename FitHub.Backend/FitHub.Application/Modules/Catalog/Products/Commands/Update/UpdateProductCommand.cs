namespace FitHub.Application.Modules.Catalog.Products.Commands.Update;

public sealed class UpdateProductCommand : IRequest
{
    public int Id { get; set; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int CategoryId { get; init; }
    public int StockQuantity { get; init; }
    public bool IsEnabled { get; init; } = true;
}
