using FitHub.Shared.Constants;

namespace FitHub.Application.Modules.Communication.Notifications.Commands.Update;

public sealed class UpdateNotificationCommandValidator : AbstractValidator<UpdateNotificationCommand>
{
    public UpdateNotificationCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Title).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.Priority).Must(p => NotificationValues.Priorities.Contains(p))
            .WithMessage("Priority must be Low, Normal or High.");
        RuleFor(x => x.Category).Must(c => NotificationValues.Categories.Contains(c))
            .WithMessage("Category must be System, Plan, Order, Message or Promotion.");
    }
}
