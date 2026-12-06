using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.Delete;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkAllRead;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.MarkRead;
using FitHub.Application.Modules.Communication.MyNotifications.Commands.Preferences;
using FitHub.Application.Modules.Communication.MyNotifications.Queries.List;
using FitHub.Application.Modules.Communication.MyNotifications.Queries.UnreadCount;
using FitHub.Application.Modules.Communication.Notifications.Commands.Create;
using FitHub.Domain.Entities.Identity;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.NotificationsTests.UnitTests;

public class MyNotificationsUnitTests
{
    private static readonly FakeAppCurrentUser Admin = new() { UserId = 1, CenterId = 1 };
    private static readonly FakeAppCurrentUser Member = new() { UserId = 2, CenterId = 1 };
    private static readonly FakeAppCurrentUser OtherMember = new() { UserId = 3, CenterId = 1 };

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.Add(new FitnessCenters { CenterID = 1, Name = "Downtown Gym", Location = "Mostar", Capacity = 100, IsActive = true, IsDeleted = false });
        ctx.Users.AddRange(NewUser(1), NewUser(2), NewUser(3));
        ctx.SaveChanges();
        return ctx;
    }

    private static Users NewUser(int id) => new()
    {
        UserID = id,
        Name = "User" + id,
        Surname = "Test",
        CenterID = 1,
        Gender = true,
        Email = $"user{id}@test.com",
        PasswordHash = "hash",
        Status = "Active",
        RoleID = 1,
        IsDeleted = false
    };

    private static Task<int> SendAsync(DatabaseContext ctx, string title, string priority, string category)
        => new CreateNotificationCommandHandler(ctx, Admin, new FakeTimeProvider()).Handle(new CreateNotificationCommand
        {
            Title = title,
            Priority = priority,
            Category = category
        }, CancellationToken.None);

    private static Task<GetMyUnreadCountQueryDto> UnreadAsync(DatabaseContext ctx, FakeAppCurrentUser user)
        => new GetMyUnreadCountQueryHandler(ctx, user).Handle(new GetMyUnreadCountQuery(), CancellationToken.None);

    private static async Task<int> MyItemIdAsync(DatabaseContext ctx, FakeAppCurrentUser user)
        => (await ctx.UserNotifications.FirstAsync(x => x.UserID == user.UserId)).UserNotificationID;

    [Fact]
    public async Task UnreadCount_ShouldCountAllAndHighPriority()
    {
        using var ctx = CreateContext();
        await SendAsync(ctx, "Holiday hours", "High", "System");
        await SendAsync(ctx, "New class", "Low", "Plan");

        var unread = await UnreadAsync(ctx, Member);

        Assert.Equal(2, unread.Total);
        Assert.Equal(1, unread.High);
    }

    [Fact]
    public async Task MarkRead_ShouldOnlyAffectCurrentUser()
    {
        using var ctx = CreateContext();
        await SendAsync(ctx, "Holiday hours", "High", "System");
        var itemId = await MyItemIdAsync(ctx, Member);

        await new MarkMyNotificationCommandHandler(ctx, Member, new FakeTimeProvider())
            .Handle(new MarkMyNotificationCommand { Id = itemId, IsRead = true }, CancellationToken.None);

        Assert.Equal(0, (await UnreadAsync(ctx, Member)).Total);
        Assert.Equal(1, (await UnreadAsync(ctx, OtherMember)).Total);
    }

    [Fact]
    public async Task MarkRead_ShouldThrowNotFound_ForAnotherUsersNotification()
    {
        using var ctx = CreateContext();
        await SendAsync(ctx, "Holiday hours", "High", "System");
        var otherItemId = await MyItemIdAsync(ctx, OtherMember);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new MarkMyNotificationCommandHandler(ctx, Member, new FakeTimeProvider())
            .Handle(new MarkMyNotificationCommand { Id = otherItemId, IsRead = true }, CancellationToken.None));
    }

    [Fact]
    public async Task MarkAllRead_AndDelete_ShouldWorkForCurrentUser()
    {
        using var ctx = CreateContext();
        await SendAsync(ctx, "One", "Normal", "System");
        await SendAsync(ctx, "Two", "Normal", "System");

        var updated = await new MarkAllMyNotificationsReadCommandHandler(ctx, Member, new FakeTimeProvider())
            .Handle(new MarkAllMyNotificationsReadCommand(), CancellationToken.None);
        await new DeleteMyNotificationCommandHandler(ctx, Member)
            .Handle(new DeleteMyNotificationCommand { Id = await MyItemIdAsync(ctx, Member) }, CancellationToken.None);

        var list = await new ListMyNotificationsQueryHandler(ctx, Member).Handle(new ListMyNotificationsQuery(), CancellationToken.None);
        Assert.Equal(2, updated);
        Assert.Equal(1, list.Total);
        Assert.True(list.Items[0].IsRead);
    }

    [Fact]
    public async Task Preferences_ShouldHideMutedCategoriesAndLowPriority_AndHighlightHigh()
    {
        using var ctx = CreateContext();
        await SendAsync(ctx, "Promo", "High", "Promotion");
        await SendAsync(ctx, "Small update", "Low", "System");
        await SendAsync(ctx, "Gym closed", "High", "System");

        await new UpdateMyNotificationPreferencesCommandHandler(ctx, Member).Handle(new UpdateMyNotificationPreferencesCommand
        {
            MutedCategories = ["Promotion"],
            MinPriority = "Normal",
            HighlightHighPriority = true
        }, CancellationToken.None);

        var list = await new ListMyNotificationsQueryHandler(ctx, Member).Handle(new ListMyNotificationsQuery(), CancellationToken.None);
        var otherList = await new ListMyNotificationsQueryHandler(ctx, OtherMember).Handle(new ListMyNotificationsQuery(), CancellationToken.None);

        Assert.Equal(["Gym closed"], list.Items.Select(x => x.Title));
        Assert.True(list.Items[0].IsHighlighted);
        Assert.Equal(3, otherList.Total);
    }
}
