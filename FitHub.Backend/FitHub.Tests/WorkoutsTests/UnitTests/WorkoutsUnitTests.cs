using FitHub.Application.Common;
using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Workout.Workouts.Commands.Create;
using FitHub.Application.Modules.Workout.Workouts.Commands.Delete;
using FitHub.Application.Modules.Workout.Workouts.Commands.Update;
using FitHub.Application.Modules.Workout.Workouts.Queries.GetById;
using FitHub.Application.Modules.Workout.Workouts.Queries.List;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.WorkoutsTests.UnitTests;

public class WorkoutsUnitTests
{
    private const int CenterId = 1;
    private const int TrainerId = 10;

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
        ctx.Users.Add(new Users
        {
            UserID = TrainerId,
            Name = "John",
            Surname = "Trainer",
            CenterID = CenterId,
            Gender = true,
            Email = "trainer@test.com",
            PasswordHash = "hash",
            Status = "Active",
            RoleID = 1,
            IsDeleted = false
        });
        ctx.SaveChanges();
        return ctx;
    }

    private static FakeAppCurrentUser Trainer => new() { UserId = TrainerId, CenterId = CenterId };

    private static Workouts NewWorkout(string name, int duration = 30, float? difficulty = 3) => new()
    {
        WorkoutID = 0,
        Name = name,
        DurationinMinutes = duration,
        Description = null,
        Difficulty = difficulty,
        NumberOfRepetitions = 10,
        NumberOfSeries = 3,
        CenterID = CenterId,
        Center = null!,
        UserID = TrainerId,
        User = null!,
        IsDeleted = false
    };

    [Fact]
    public async Task Create_ShouldPersistWorkout_WithUserFromCurrentUser()
    {
        using var ctx = CreateContext();

        var id = await new CreateWorkoutCommandHandler(ctx, Trainer).Handle(new CreateWorkoutCommand
        {
            Name = "  Full body  ",
            DurationInMinutes = 45,
            Description = "   ",
            Difficulty = 4,
            NumberOfRepetitions = 12,
            NumberOfSeries = 4
        }, CancellationToken.None);

        var entity = await ctx.Workouts.FindAsync(id);
        Assert.NotNull(entity);
        Assert.Equal("Full body", entity.Name);
        Assert.Null(entity.Description);
        Assert.Equal(45, entity.DurationinMinutes);
        Assert.Equal(TrainerId, entity.UserID);
        Assert.Equal(CenterId, entity.CenterID);
    }

    [Fact]
    public async Task Create_ShouldThrowNotFound_WhenCenterDoesNotExist()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new CreateWorkoutCommandHandler(ctx, Trainer)
            .Handle(new CreateWorkoutCommand { Name = "HIIT", DurationInMinutes = 20, CenterID = 999 }, CancellationToken.None));
    }

    [Fact]
    public async Task Create_ShouldThrowUnauthorized_WhenNoCurrentUser()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketUnauthorizedException>(() => new CreateWorkoutCommandHandler(ctx, new FakeAppCurrentUser())
            .Handle(new CreateWorkoutCommand { Name = "HIIT", DurationInMinutes = 20 }, CancellationToken.None));
    }

    [Fact]
    public void CreateValidator_ShouldRejectOutOfRangeValues()
    {
        var result = new CreateWorkoutCommandValidator().Validate(new CreateWorkoutCommand
        {
            Name = "",
            DurationInMinutes = 0,
            Difficulty = 6,
            NumberOfSeries = 101
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateWorkoutCommand.Name));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateWorkoutCommand.DurationInMinutes));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateWorkoutCommand.Difficulty));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateWorkoutCommand.NumberOfSeries));
    }

    [Fact]
    public async Task Update_ShouldModifyWorkout_AndSetUpdatedAt()
    {
        using var ctx = CreateContext();
        var workout = NewWorkout("Old name");
        ctx.Workouts.Add(workout);
        await ctx.SaveChangesAsync();
        var clock = new FakeTimeProvider(new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero));

        await new UpdateWorkoutCommandHandler(ctx, clock).Handle(new UpdateWorkoutCommand
        {
            Id = workout.WorkoutID,
            Name = " New name ",
            DurationInMinutes = 60,
            Difficulty = 5
        }, CancellationToken.None);

        var updated = await ctx.Workouts.AsNoTracking().FirstAsync(x => x.WorkoutID == workout.WorkoutID);
        Assert.Equal("New name", updated.Name);
        Assert.Equal(60, updated.DurationinMinutes);
        Assert.Equal(5, updated.Difficulty);
        Assert.Equal(new DateTime(2026, 1, 15, 10, 0, 0, DateTimeKind.Utc), updated.UpdatedAtUTC);
    }

    [Fact]
    public async Task Update_ShouldThrowNotFound_WhenMissing()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new UpdateWorkoutCommandHandler(ctx, new FakeTimeProvider())
            .Handle(new UpdateWorkoutCommand { Id = 404, Name = "X", DurationInMinutes = 10 }, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_ShouldSoftDelete_AndHideFromQueries()
    {
        using var ctx = CreateContext();
        var workout = NewWorkout("Cardio");
        ctx.Workouts.Add(workout);
        await ctx.SaveChangesAsync();

        await new DeleteWorkoutCommandHandler(ctx)
            .Handle(new DeleteWorkoutCommand { Id = workout.WorkoutID }, CancellationToken.None);

        var raw = await ctx.Workouts.IgnoreQueryFilters().AsNoTracking()
            .FirstAsync(x => x.WorkoutID == workout.WorkoutID);
        Assert.True(raw.IsDeleted);

        var list = await new ListWorkoutsQueryHandler(ctx).Handle(new ListWorkoutsQuery(), CancellationToken.None);
        Assert.Equal(0, list.Total);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new GetWorkoutByIdQueryHandler(ctx)
            .Handle(new GetWorkoutByIdQuery { Id = workout.WorkoutID }, CancellationToken.None));
    }

    [Fact]
    public async Task List_ShouldFilterByDurationAndDifficulty_AndPage()
    {
        using var ctx = CreateContext();
        ctx.Workouts.AddRange(
            NewWorkout("Short easy", 15, 1),
            NewWorkout("Medium", 40, 3),
            NewWorkout("Long hard", 90, 5),
            NewWorkout("Medium hard", 45, 4));
        await ctx.SaveChangesAsync();

        var result = await new ListWorkoutsQueryHandler(ctx).Handle(new ListWorkoutsQuery
        {
            MinDuration = 30,
            MaxDuration = 60,
            MinDifficulty = 3,
            Paging = new PageRequest { Page = 1, PageSize = 1 }
        }, CancellationToken.None);

        Assert.Equal(2, result.Total);
        Assert.Single(result.Items);
        Assert.Equal("Medium", result.Items[0].Name);
        Assert.Equal("John Trainer", result.Items[0].TrainerName);
        Assert.Equal("Downtown Gym", result.Items[0].CenterName);
    }
}
