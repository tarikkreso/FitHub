using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Training.FitnessPlans.Commands.Delete;
using FitHub.Application.Modules.Workout.FitnessPlans.Commands.Create;
using FitHub.Application.Modules.Workout.FitnessPlans.Commands.Update;
using FitHub.Application.Modules.Workout.FitnessPlans.Queries.Types;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.FitnessPlansTests.UnitTests;

public class FitnessPlansAdminUnitTests
{
    private const int CenterId = 1;
    private const int AdminId = 5;
    private static readonly DateTimeOffset Now = new(2026, 3, 10, 9, 30, 0, TimeSpan.Zero);

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var ctx = new DatabaseContext(options, new FakeTimeProvider());
        ctx.FitnessCenters.Add(new FitnessCenters
        {
            CenterID = CenterId,
            Name = "Downtown Gym",
            Location = "Mostar",
            Capacity = 100,
            IsActive = true,
            IsDeleted = false
        });
        ctx.FitnessPlanTypes.AddRange(
            new FitnessPlanTypes { TypeID = 1, Title = "Weight loss" },
            new FitnessPlanTypes { TypeID = 2, Title = "Strength" });
        ctx.SaveChanges();
        return ctx;
    }

    private static FitnessPlans NewPlan() => new()
    {
        Title = "Old plan",
        Description = null,
        Difficulty = "Beginner",
        Price = 10,
        DailyDurationInMinutes = 30,
        DurationInWeeks = 4,
        ReviewsNumber = 7,
        AverageRating = 4.5f,
        CenterID = CenterId,
        FitnessPlanTypeID = 1,
        UserID = AdminId,
        IsDeleted = false,
        CreatedAtUtc = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
    };

    [Fact]
    public async Task Create_ShouldTakeAuthorCenterAndDateFromServer()
    {
        using var ctx = CreateContext();
        var handler = new CreateFitnessPlanCommandHandler(
            ctx, new FakeAppCurrentUser { UserId = AdminId, CenterId = CenterId }, new FakeTimeProvider(Now));

        var id = await handler.Handle(new CreateFitnessPlanCommand
        {
            Title = "  Summer shred  ",
            Price = 25,
            FitnessPlanTypeID = 1
        }, CancellationToken.None);

        var plan = await ctx.FitnessPlans.FindAsync(id);
        Assert.NotNull(plan);
        Assert.Equal("Summer shred", plan.Title);
        Assert.Equal(AdminId, plan.UserID);
        Assert.Equal(CenterId, plan.CenterID);
        Assert.Equal(Now.UtcDateTime, plan.CreatedAtUtc);
    }

    [Fact]
    public async Task Create_ShouldThrowNotFound_WhenPlanTypeDoesNotExist()
    {
        using var ctx = CreateContext();
        var handler = new CreateFitnessPlanCommandHandler(
            ctx, new FakeAppCurrentUser { UserId = AdminId, CenterId = CenterId }, new FakeTimeProvider(Now));

        await Assert.ThrowsAsync<MarketNotFoundException>(() => handler.Handle(
            new CreateFitnessPlanCommand { Title = "Plan", Price = 10, FitnessPlanTypeID = 99 }, CancellationToken.None));
    }

    [Fact]
    public void CreateValidator_ShouldRejectInvalidValues()
    {
        var result = new CreateFitnessPlanCommandValidator().Validate(new CreateFitnessPlanCommand
        {
            Title = "",
            Difficulty = "Extreme",
            Price = -1,
            DurationInWeeks = 60,
            FitnessPlanTypeID = 0
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateFitnessPlanCommand.Title));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateFitnessPlanCommand.Difficulty));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateFitnessPlanCommand.Price));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateFitnessPlanCommand.DurationInWeeks));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateFitnessPlanCommand.FitnessPlanTypeID));
    }

    [Fact]
    public async Task Update_ShouldChangeFieldsAndType_ButKeepRatings()
    {
        using var ctx = CreateContext();
        var plan = NewPlan();
        ctx.FitnessPlans.Add(plan);
        await ctx.SaveChangesAsync();

        await new UpdateFitnessPlanCommandHandler(ctx, new FakeTimeProvider(Now)).Handle(new UpdateFitnessPlanCommand
        {
            Id = plan.PlanID,
            Title = "New plan",
            Difficulty = "Advanced",
            Price = 40,
            FitnessPlanTypeID = 2
        }, CancellationToken.None);

        var updated = await ctx.FitnessPlans.AsNoTracking().FirstAsync(x => x.PlanID == plan.PlanID);
        Assert.Equal("New plan", updated.Title);
        Assert.Equal(2, updated.FitnessPlanTypeID);
        Assert.Equal(7, updated.ReviewsNumber);
        Assert.Equal(4.5f, updated.AverageRating);
        Assert.Equal(Now.UtcDateTime, updated.ModifiedAtUtc);
    }

    [Fact]
    public async Task Delete_ShouldSoftDelete_AndSecondDeleteThrowsNotFound()
    {
        using var ctx = CreateContext();
        var plan = NewPlan();
        ctx.FitnessPlans.Add(plan);
        await ctx.SaveChangesAsync();
        var handler = new DeleteFitnessPlanCommandHandler(ctx);

        await handler.Handle(new DeleteFitnessPlanCommand { Id = plan.PlanID }, CancellationToken.None);

        var raw = await ctx.FitnessPlans.IgnoreQueryFilters().AsNoTracking().FirstAsync(x => x.PlanID == plan.PlanID);
        Assert.True(raw.IsDeleted);
        await Assert.ThrowsAsync<MarketNotFoundException>(() =>
            handler.Handle(new DeleteFitnessPlanCommand { Id = plan.PlanID }, CancellationToken.None));
    }

    [Fact]
    public async Task ListTypes_ShouldReturnTypesSortedByTitle()
    {
        using var ctx = CreateContext();

        var types = await new ListFitnessPlanTypesQueryHandler(ctx)
            .Handle(new ListFitnessPlanTypesQuery(), CancellationToken.None);

        Assert.Equal(["Strength", "Weight loss"], types.Select(t => t.Title));
    }
}
