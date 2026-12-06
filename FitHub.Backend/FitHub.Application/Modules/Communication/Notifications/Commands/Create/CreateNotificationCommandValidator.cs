using FitHub.Shared.Constants;

namespace FitHub.Application.Modules.Communication.Notifications.Commands.Create;

public sealed class CreateNotificationCommandValidator : AbstractValidator<CreateNotificationCommand>
{
    public CreateNotificationCommandValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Priority).Must(p => NotificationValues.Priorities.Contains(p))
            .WithMessage("Priority must be Low, Normal or High.");
        RuleFor(x => x.Category).Must(c => NotificationValues.Categories.Contains(c))
            .WithMessage("Category must be System, Plan, Order, Message or Promotion.");
        RuleFor(x => x.CenterID).GreaterThan(0).When(x => x.CenterID.HasValue);
        RuleFor(x => x.TargetUserID).GreaterThan(0).When(x => x.TargetUserID.HasValue);
    }
}
