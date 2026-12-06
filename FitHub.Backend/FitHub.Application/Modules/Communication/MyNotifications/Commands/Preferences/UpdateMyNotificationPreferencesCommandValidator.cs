using FitHub.Shared.Constants;

namespace FitHub.Application.Modules.Communication.MyNotifications.Commands.Preferences;

public sealed class UpdateMyNotificationPreferencesCommandValidator : AbstractValidator<UpdateMyNotificationPreferencesCommand>
{
    public UpdateMyNotificationPreferencesCommandValidator()
    {
        RuleFor(x => x.MinPriority).Must(p => NotificationValues.Priorities.Contains(p))
            .WithMessage("Minimum priority must be Low, Normal or High.");
        RuleForEach(x => x.MutedCategories).Must(c => NotificationValues.Categories.Contains(c))
            .WithMessage("Unknown notification category.");
    }
}
