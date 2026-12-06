using FitHub.Domain.Entities.Communication;
using NotificationEntity = FitHub.Domain.Entities.Communication.Notifications;

namespace FitHub.Application.Modules.Communication.Notifications.Commands.Create;

public sealed class CreateNotificationCommandHandler(IAppDbContext ctx, IAppCurrentUser currentUser, TimeProvider clock)
    : IRequestHandler<CreateNotificationCommand, int>
{
    public async Task<int> Handle(CreateNotificationCommand request, CancellationToken ct)
    {
        if (currentUser.UserId is null)
            throw new MarketUnauthorizedException("Authentication is required.");

        var centerId = request.CenterID ?? currentUser.CenterId
            ?? throw new MarketBusinessRuleException("notification.center_required", "Fitness center is required.", 400);

        if (!await ctx.FitnessCenters.AnyAsync(c => c.CenterID == centerId && !c.IsDeleted, ct))
            throw new MarketNotFoundException($"Fitness center (ID={centerId}) doesn't exist.");

        var recipientIds = await ctx.Users
            .Where(u => !u.IsDeleted && u.CenterID == centerId)
            .Where(u => request.TargetUserID == null || u.UserID == request.TargetUserID)
            .Select(u => u.UserID)
            .ToListAsync(ct);

        if (request.TargetUserID.HasValue && recipientIds.Count == 0)
            throw new MarketNotFoundException($"User (ID={request.TargetUserID}) doesn't exist in this center.");

        var notification = new NotificationEntity
        {
            NotificationID = 0,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            IsRead = null,
            CenterID = centerId,
            FitnessCenter = null!,
            UserSenderID = currentUser.UserId.Value,
            UserSender = null!,
            IsDeleted = false,
            CreatedAtUtc = clock.GetUtcNow().UtcDateTime,
            Priority = request.Priority,
            Category = request.Category,
            TargetUserID = request.TargetUserID,
            Recipients = recipientIds
                .Select(userId => new UserNotifications
                {
                    NotificationID = 0,
                    UserID = userId,
                    IsRead = false,
                    IsDeleted = false
                })
                .ToList()
        };

        ctx.Notifications.Add(notification);
        await ctx.SaveChangesAsync(ct);

        return notification.NotificationID;
    }
}
