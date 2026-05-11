namespace FitHub.Application.Modules.Catalog.Products.Queries.List;

public sealed class ListProductsQueryDto
{
    public int Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public decimal Price { get; init; }
    public int StockQuantity { get; init; }
    public string CategoryName { get; init; } = string.Empty;
    public bool IsEnabled { get; init; }
}
