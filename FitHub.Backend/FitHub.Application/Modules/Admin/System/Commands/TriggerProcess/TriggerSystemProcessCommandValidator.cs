namespace FitHub.Application.Modules.Admin.System.Commands.TriggerProcess;

public sealed class TriggerSystemProcessCommandValidator : AbstractValidator<TriggerSystemProcessCommand>
{
    public TriggerSystemProcessCommandValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(80);
    }
}
