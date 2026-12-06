using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Admin.AdminHome.Queries.GetSummary;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Store;
using FitHub.Domain.Entities.Training;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.AdminHomeTests.UnitTests;

public class AdminHomeUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 15, 12, 0, 0, TimeSpan.Zero);

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.AddRange(
            new FitnessCenters { CenterID = 1, Name = "Downtown Gym", Location = "Mostar", Capacity = 100, IsActive = true, IsDeleted = false },
            new FitnessCenters { CenterID = 2, Name = "Other Gym", Location = "Sarajevo", Capacity = 50, IsActive = true, IsDeleted = false });
        ctx.Users.AddRange(
            NewUser(1, "Admin", 1, 3),
            NewUser(2, "Member", 1, 1),
            NewUser(3, "Member2", 1, 1),
            NewUser(4, "Other", 2, 1));
        ctx.FitnessPlans.AddRange(NewPlan("Plan A", 1), NewPlan("Plan B", 1), NewPlan("Other plan", 2));
        ctx.Orders.AddRange(
            NewOrder(1, "Paid", 100m, Now.UtcDateTime.AddHours(-1)),
            NewOrder(1, "Pending", 40m, Now.UtcDateTime.AddDays(-2)),
            NewOrder(1, "Paid", 999m, Now.UtcDateTime.AddMonths(-2)),
            NewOrder(2, "Paid", 500m, Now.UtcDateTime.AddHours(-2)));
        ctx.SaveChanges();
        return ctx;
    }

    private static Users NewUser(int id, string name, int centerId, int roleId) => new()
    {
        UserID = id,
        Name = name,
        Surname = "Test",
        CenterID = centerId,
        Gender = true,
        Email = $"{name}@test.com",
        PasswordHash = "hash",
        Status = "Active",
        RoleID = roleId,
        IsDeleted = false
    };

    private static FitnessPlans NewPlan(string title, int centerId) => new()
    {
        Title = title,
        Description = null,
        Difficulty = "Beginner",
        Price = 20,
        DailyDurationInMinutes = 30,
        DurationInWeeks = 4,
        ReviewsNumber = 0,
        AverageRating = 0,
        CenterID = centerId,
        FitnessPlanTypeID = 1,
        UserID = 1,
        IsDeleted = false,
        CreatedAtUtc = Now.UtcDateTime.AddDays(-1)
    };

    private static Orders NewOrder(int centerId, string status, decimal total, DateTime createdAt) => new()
    {
        CenterID = centerId,
        UserID = 2,
        Status = status,
        TotalAmount = total,
        CreatedAt = createdAt,
        FirstName = "Ana",
        LastName = "Anic",
        Email = "ana@test.com"
    };

    [Fact]
    public async Task Summary_ShouldCountOnlyCurrentUsersCenter()
    {
        using var ctx = CreateContext();
        var handler = new GetAdminHomeSummaryQueryHandler(
            ctx, new FakeAppCurrentUser { UserId = 1, CenterId = 1 }, new FakeTimeProvider(Now));

        var result = await handler.Handle(new GetAdminHomeSummaryQuery(), CancellationToken.None);

        Assert.Equal("Admin", result.UserName);
        Assert.Equal("Downtown Gym", result.CenterName);
        Assert.Equal(2, result.ActivePlans);
        Assert.Equal(2, result.Members);
        Assert.Equal(1, result.Staff);
        Assert.Equal(1, result.OrdersToday);
        Assert.Equal(100m, result.RevenueThisMonth);
        Assert.Equal(1, result.PendingOrders);
        Assert.Equal(3, result.RecentOrders.Count);
        Assert.Equal(2, result.RecentPlans.Count);
    }

    [Fact]
    public async Task Summary_ShouldThrowUnauthorized_WhenNoCurrentUser()
    {
        using var ctx = CreateContext();
        var handler = new GetAdminHomeSummaryQueryHandler(ctx, new FakeAppCurrentUser(), new FakeTimeProvider(Now));

        await Assert.ThrowsAsync<MarketUnauthorizedException>(() =>
            handler.Handle(new GetAdminHomeSummaryQuery(), CancellationToken.None));
    }
}
