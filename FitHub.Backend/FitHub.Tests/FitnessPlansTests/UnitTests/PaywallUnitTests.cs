using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;
using FitHub.Application.Modules.Workout.FitnessPlans.Queries.Content;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Store;
using FitHub.Domain.Entities.Training;
using FitHub.Shared.Constants;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.FitnessPlansTests.UnitTests;

public class PaywallUnitTests
{
    private const int TrainerId = 1;
    private const int BuyerId = 2;
    private const int VisitorId = 3;

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.Add(new FitnessCenters { CenterID = 1, Name = "Downtown Gym", Location = "Mostar", Capacity = 100, IsActive = true, IsDeleted = false });
        ctx.FitnessPlanTypes.Add(new FitnessPlanTypes { TypeID = 1, Title = "Strength" });
        ctx.SaveChanges();
        return ctx;
    }

    private static async Task<int> CreatePlanAsync(DatabaseContext ctx)
    {
        var handler = new CreateFitnessPlanCommandHandler(
            ctx, new FakeAppCurrentUser { UserId = TrainerId, CenterId = 1, RoleId = RoleIds.User }, new FakeTimeProvider());
        return await handler.Handle(new CreateFitnessPlanCommand
        {
            Title = "Strength 4 weeks",
            Price = 20,
            DurationInWeeks = 4,
            FitnessPlanTypeID = 1
        }, CancellationToken.None);
    }

    private static void AddOrder(DatabaseContext ctx, int planId, string status) => ctx.Orders.Add(new Orders
    {
        CenterID = 1,
        UserID = BuyerId,
        Status = status,
        TotalAmount = 20,
        FirstName = "Ana",
        LastName = "Anic",
        Email = "ana@test.com",
        Items = [new OrderItems { FitnessPlanID = planId, Quantity = 1, Price = 20 }]
    });

    private static Task<GetFitnessPlanContentQueryDto> ContentAsync(DatabaseContext ctx, FakeAppCurrentUser user, int planId)
        => new GetFitnessPlanContentQueryHandler(ctx, user).Handle(new GetFitnessPlanContentQuery { PlanId = planId }, CancellationToken.None);

    [Fact]
    public async Task Visitor_ShouldOnlyGetPreviewContent()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx);

        var content = await ContentAsync(ctx, new FakeAppCurrentUser(), planId);

        Assert.False(content.HasAccess);
        Assert.Equal(3, content.LockedCount);
        Assert.NotNull(content.Sessions.Single(s => s.IsPreview).Content);
        Assert.All(content.Sessions.Where(s => s.IsLocked), s => Assert.Null(s.Content));
    }

    [Fact]
    public async Task Buyer_WithPaidOrder_ShouldGetAllContent()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx);
        AddOrder(ctx, planId, "Paid");
        await ctx.SaveChangesAsync();

        var content = await ContentAsync(ctx, new FakeAppCurrentUser { UserId = BuyerId, RoleId = RoleIds.User }, planId);

        Assert.True(content.HasAccess);
        Assert.Equal(0, content.LockedCount);
        Assert.All(content.Sessions, s => Assert.NotNull(s.Content));
    }

    [Fact]
    public async Task Buyer_WithUnpaidOrder_ShouldStayLocked()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx);
        AddOrder(ctx, planId, "Pending");
        await ctx.SaveChangesAsync();

        var content = await ContentAsync(ctx, new FakeAppCurrentUser { UserId = BuyerId, RoleId = RoleIds.User }, planId);

        Assert.False(content.HasAccess);
    }

    [Fact]
    public async Task AuthorAndAdmin_ShouldHaveAccess()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx);

        var author = await ContentAsync(ctx, new FakeAppCurrentUser { UserId = TrainerId, RoleId = RoleIds.User }, planId);
        var admin = await ContentAsync(ctx, new FakeAppCurrentUser { UserId = VisitorId, RoleId = RoleIds.Admin }, planId);

        Assert.True(author.HasAccess);
        Assert.True(admin.HasAccess);
    }

    [Fact]
    public async Task UnknownPlan_ShouldThrowNotFound()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketNotFoundException>(() => ContentAsync(ctx, new FakeAppCurrentUser(), 999));
    }
}
