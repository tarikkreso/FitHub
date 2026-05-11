namespace FitHub.Application.Modules.Catalog.Products.Commands.Delete;

public sealed class DeleteProductCommand : IRequest
{
    public int Id { get; init; }
}
