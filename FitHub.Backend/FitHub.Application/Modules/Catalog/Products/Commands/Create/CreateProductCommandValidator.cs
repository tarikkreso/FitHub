using FitHub.Domain.Entities.Catalog;

namespace FitHub.Application.Modules.Catalog.Products.Commands.Create;

public sealed class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(ProductEntity.Constraints.NameMaxLength);
        RuleFor(x => x.Description).MaximumLength(ProductEntity.Constraints.DescriptionMaxLength);
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoryId).GreaterThan(0);
    }
}
