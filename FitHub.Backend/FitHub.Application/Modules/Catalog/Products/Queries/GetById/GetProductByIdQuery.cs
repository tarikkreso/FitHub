namespace FitHub.Application.Modules.Catalog.Products.Queries.GetById;

public sealed class GetProductByIdQuery : IRequest<GetProductByIdQueryDto>
{
    public int Id { get; init; }
}
