using FitHub.Application.Common;
using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Communication.Notifications.Commands.Create;
using FitHub.Application.Modules.Communication.Notifications.Commands.Delete;
using FitHub.Application.Modules.Communication.Notifications.Commands.Update;
using FitHub.Application.Modules.Communication.Notifications.Queries.GetById;
using FitHub.Application.Modules.Communication.Notifications.Queries.List;
using FitHub.Domain.Entities.Identity;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.NotificationsTests.UnitTests;

public class NotificationsUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 9, 0, 0, TimeSpan.Zero);
    private static readonly FakeAppCurrentUser Admin = new() { UserId = 1, CenterId = 1 };

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.AddRange(
            new FitnessCenters { CenterID = 1, Name = "Downtown Gym", Location = "Mostar", Capacity = 100, IsActive = true, IsDeleted = false },
            new FitnessCenters { CenterID = 2, Name = "Other Gym", Location = "Sarajevo", Capacity = 50, IsActive = true, IsDeleted = false });
        ctx.Users.AddRange(NewUser(1, 1), NewUser(2, 1), NewUser(3, 1), NewUser(4, 2));
        ctx.SaveChanges();
        return ctx;
    }

    private static Users NewUser(int id, int centerId) => new()
    {
        UserID = id,
        Name = "User" + id,
        Surname = "Test",
        CenterID = centerId,
        Gender = true,
        Email = $"user{id}@test.com",
        PasswordHash = "hash",
        Status = "Active",
        RoleID = 1,
        IsDeleted = false
    };

    private static Task<int> CreateAsync(DatabaseContext ctx, string title, string priority = "Normal", int? targetUserId = null)
        => new CreateNotificationCommandHandler(ctx, Admin, new FakeTimeProvider(Now)).Handle(new CreateNotificationCommand
        {
            Title = title,
            Priority = priority,
            Category = "System",
            TargetUserID = targetUserId
        }, CancellationToken.None);

    [Fact]
    public async Task Create_ShouldSendToAllUsersOfTheCenter()
    {
        using var ctx = CreateContext();

        var id = await CreateAsync(ctx, "Gym closed on Monday");

        var details = await new GetNotificationByIdQueryHandler(ctx)
            .Handle(new GetNotificationByIdQuery { Id = id }, CancellationToken.None);
        Assert.Equal(3, details.RecipientsCount);
        Assert.Equal(0, details.ReadCount);
        Assert.Equal(1, details.UserSenderID);
        Assert.Equal(Now.UtcDateTime, details.CreatedAtUtc);
    }

    [Fact]
    public async Task Create_ShouldSendToOneUser_WhenTargetIsSet()
    {
        using var ctx = CreateContext();

        var id = await CreateAsync(ctx, "Your plan is ready", targetUserId: 2);

        var recipients = await ctx.UserNotifications.Where(x => x.NotificationID == id).Select(x => x.UserID).ToListAsync();
        Assert.Equal([2], recipients);
    }

    [Fact]
    public async Task Create_ShouldThrowNotFound_WhenTargetUserIsInAnotherCenter()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketNotFoundException>(() => CreateAsync(ctx, "Hello", targetUserId: 4));
    }

    [Fact]
    public void Validator_ShouldRejectUnknownPriorityAndCategory()
    {
        var result = new CreateNotificationCommandValidator().Validate(new CreateNotificationCommand
        {
            Title = "",
            Priority = "Urgent",
            Category = "Other"
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateNotificationCommand.Title));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateNotificationCommand.Priority));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateNotificationCommand.Category));
    }

    [Fact]
    public async Task Update_ShouldChangeTextAndPriority()
    {
        using var ctx = CreateContext();
        var id = await CreateAsync(ctx, "Old title");

        await new UpdateNotificationCommandHandler(ctx).Handle(new UpdateNotificationCommand
        {
            Id = id,
            Title = " New title ",
            Priority = "High",
            Category = "Promotion"
        }, CancellationToken.None);

        var entity = await ctx.Notifications.AsNoTracking().SingleAsync(x => x.NotificationID == id);
        Assert.Equal("New title", entity.Title);
        Assert.Equal("High", entity.Priority);
        Assert.Equal("Promotion", entity.Category);
    }

    [Fact]
    public async Task Delete_ShouldSoftDeleteNotificationAndRecipients()
    {
        using var ctx = CreateContext();
        var id = await CreateAsync(ctx, "To delete");

        await new DeleteNotificationCommandHandler(ctx).Handle(new DeleteNotificationCommand { Id = id }, CancellationToken.None);

        Assert.True((await ctx.Notifications.IgnoreQueryFilters().SingleAsync(x => x.NotificationID == id)).IsDeleted);
        Assert.All(await ctx.UserNotifications.IgnoreQueryFilters().Where(x => x.NotificationID == id).ToListAsync(),
            r => Assert.True(r.IsDeleted));
    }

    [Fact]
    public async Task List_ShouldFilterByPriorityAndSearch_AndPage()
    {
        using var ctx = CreateContext();
        await CreateAsync(ctx, "Holiday hours", "High");
        await CreateAsync(ctx, "New yoga class", "Low");
        await CreateAsync(ctx, "Holiday promo", "High");

        var result = await new ListNotificationsQueryHandler(ctx).Handle(new ListNotificationsQuery
        {
            Search = "holiday",
            Priority = "High",
            Paging = new PageRequest { Page = 1, PageSize = 1 }
        }, CancellationToken.None);

        Assert.Equal(2, result.Total);
        Assert.Single(result.Items);
        Assert.Equal("Downtown Gym", result.Items[0].CenterName);
    }
}
