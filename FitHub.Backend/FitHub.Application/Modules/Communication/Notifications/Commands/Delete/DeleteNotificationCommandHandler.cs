namespace FitHub.Application.Modules.Communication.Notifications.Commands.Delete;

public sealed class DeleteNotificationCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteNotificationCommand>
{
    public async Task Handle(DeleteNotificationCommand request, CancellationToken ct)
    {
        var entity = await ctx.Notifications
            .Include(x => x.Recipients)
            .FirstOrDefaultAsync(x => x.NotificationID == request.Id && !x.IsDeleted, ct)
            ?? throw new MarketNotFoundException($"Notification (ID={request.Id}) doesn't exist.");

        entity.IsDeleted = true;
        foreach (var recipient in entity.Recipients)
            recipient.IsDeleted = true;

        await ctx.SaveChangesAsync(ct);
    }
}
