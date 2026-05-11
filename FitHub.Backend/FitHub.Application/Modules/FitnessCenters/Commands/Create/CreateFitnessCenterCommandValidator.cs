namespace FitHub.Application.Modules.FitnessCenters.Commands.Create;

public sealed class CreateFitnessCenterCommandValidator : AbstractValidator<CreateFitnessCenterCommand>
{
    public CreateFitnessCenterCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Location).MaximumLength(200);
        RuleFor(x => x.Capacity).GreaterThan(0).When(x => x.Capacity.HasValue);
    }
}
