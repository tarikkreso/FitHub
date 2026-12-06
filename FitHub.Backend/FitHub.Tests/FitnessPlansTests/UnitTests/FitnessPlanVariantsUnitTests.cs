using FitHub.Application.Modules.Cart.Commands.AddToCart;
using FitHub.Application.Modules.Orders.Commands.Create;
using FitHub.Application.Modules.Workout.FitnessPlans;
using FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;
using FitHub.Application.Modules.Workout.FitnessPlans.Queries.GetById;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.FitnessPlansTests.UnitTests;

public class FitnessPlanVariantsUnitTests
{
    private const int UserId = 7;

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.Add(new FitnessCenters { CenterID = 1, Name = "Downtown Gym", Location = "Mostar", Capacity = 100, IsActive = true, IsDeleted = false });
        ctx.FitnessPlanTypes.Add(new FitnessPlanTypes { TypeID = 1, Title = "Strength" });
        ctx.Users.Add(new Users
        {
            UserID = UserId,
            Name = "Ana",
            Surname = "Anic",
            CenterID = 1,
            Gender = false,
            Email = "ana@test.com",
            PasswordHash = "hash",
            Status = "Active",
            RoleID = 1,
            IsDeleted = false
        });
        ctx.SaveChanges();
        return ctx;
    }

    private static async Task<int> CreatePlanAsync(DatabaseContext ctx, float price)
    {
        var handler = new CreateFitnessPlanCommandHandler(
            ctx, new FakeAppCurrentUser { UserId = UserId, CenterId = 1 }, new FakeTimeProvider());
        return await handler.Handle(new CreateFitnessPlanCommand
        {
            Title = "Strength plan",
            Price = price,
            FitnessPlanTypeID = 1
        }, CancellationToken.None);
    }

    [Fact]
    public void Defaults_ShouldCreateThreeDurationsWithHigherPrices()
    {
        var variants = FitnessPlanVariantDefaults.Create(20);

        Assert.Equal([4, 8, 12], variants.Select(v => v.DurationInWeeks));
        Assert.Equal([20m, 36m, 50m], variants.Select(v => v.Price));
    }

    [Fact]
    public async Task CreatePlan_ShouldAddDefaultVariants_VisibleInDetails()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx, 10);

        var details = await new GetFitnessPlanByIdQueryHandler(ctx)
            .Handle(new GetFitnessPlanByIdQuery { Id = planId }, CancellationToken.None);

        Assert.Equal(["4 weeks", "8 weeks", "12 weeks"], details.Variants.Select(v => v.Name));
    }

    [Fact]
    public async Task AddToCartValidator_ShouldRejectVariantOfAnotherPlan()
    {
        using var ctx = CreateContext();
        var planA = await CreatePlanAsync(ctx, 10);
        var planB = await CreatePlanAsync(ctx, 30);
        var variantOfB = await ctx.FitnessPlanVariants.Where(v => v.PlanID == planB).Select(v => v.VariantID).FirstAsync();

        var result = await new AddToCartCommandValidator(ctx).ValidateAsync(new AddToCartCommand
        {
            FitnessPlanID = planA,
            Quantity = 1,
            VariantID = variantOfB
        });

        Assert.False(result.IsValid);
    }

    [Fact]
    public async Task CartAndOrder_ShouldUseSelectedVariantPrice()
    {
        using var ctx = CreateContext();
        var planId = await CreatePlanAsync(ctx, 20);
        var eightWeeks = await ctx.FitnessPlanVariants.FirstAsync(v => v.PlanID == planId && v.DurationInWeeks == 8);
        var user = new FakeAppCurrentUser { UserId = UserId, CenterId = 1 };

        await new AddToCartCommandHandler(ctx, user).Handle(new AddToCartCommand
        {
            FitnessPlanID = planId,
            Quantity = 1,
            VariantID = eightWeeks.VariantID
        }, CancellationToken.None);

        var cartItem = await ctx.CartItems.SingleAsync();
        Assert.Equal(36m, cartItem.Price);

        var orderId = await new CreateOrderCommandHandler(ctx, user).Handle(new CreateOrderCommand
        {
            FirstName = "Ana",
            LastName = "Anic",
            Email = "ana@test.com",
            Address = "Street 1",
            City = "Mostar",
            ZipCode = "88000",
            Country = "BiH"
        }, CancellationToken.None);

        var order = await ctx.Orders.Include(o => o.Items).SingleAsync(o => o.OrderID == orderId);
        Assert.Equal(36m, order.TotalAmount);
        Assert.Equal("8 weeks", order.Items.Single().VariantName);
    }
}
