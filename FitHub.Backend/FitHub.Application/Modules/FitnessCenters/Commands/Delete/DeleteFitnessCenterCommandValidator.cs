namespace FitHub.Application.Modules.FitnessCenters.Commands.Delete;

public sealed class DeleteFitnessCenterCommandValidator : AbstractValidator<DeleteFitnessCenterCommand>
{
    public DeleteFitnessCenterCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
