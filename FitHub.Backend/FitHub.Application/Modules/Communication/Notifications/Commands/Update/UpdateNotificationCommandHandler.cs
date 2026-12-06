namespace FitHub.Application.Modules.Communication.Notifications.Commands.Update;

public sealed class UpdateNotificationCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateNotificationCommand>
{
    public async Task Handle(UpdateNotificationCommand request, CancellationToken ct)
    {
        var entity = await ctx.Notifications.FirstOrDefaultAsync(x => x.NotificationID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Notification (ID={request.Id}) doesn't exist.");

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.Priority = request.Priority;
        entity.Category = request.Category;

        await ctx.SaveChangesAsync(ct);
    }
}
