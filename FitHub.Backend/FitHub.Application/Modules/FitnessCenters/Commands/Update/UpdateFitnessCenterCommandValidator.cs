namespace FitHub.Application.Modules.FitnessCenters.Commands.Update;

public sealed class UpdateFitnessCenterCommandValidator : AbstractValidator<UpdateFitnessCenterCommand>
{
    public UpdateFitnessCenterCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(120);
        RuleFor(x => x.Location).MaximumLength(200);
        RuleFor(x => x.Capacity).GreaterThan(0).When(x => x.Capacity.HasValue);
    }
}
