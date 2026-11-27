using FitHub.Application.Common;
using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Workout.Exercises.Commands.Create;
using FitHub.Application.Modules.Workout.Exercises.Commands.Delete;
using FitHub.Application.Modules.Workout.Exercises.Commands.Update;
using FitHub.Application.Modules.Workout.Exercises.Queries.GetById;
using FitHub.Application.Modules.Workout.Exercises.Queries.List;
using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Training;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.ExercisesTests.UnitTests;

public class ExercisesUnitTests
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

    private static Exercises NewExercise(string title, int userId = TrainerId) => new()
    {
        ExerciseID = 0,
        Title = title,
        Description = null,
        ImageURL = null,
        VideoURL = null,
        CenterID = CenterId,
        Center = null!,
        UserID = userId,
        User = null!,
        IsDeleted = false
    };

    [Fact]
    public async Task Create_ShouldPersistExercise_WithUserFromCurrentUser()
    {
        using var ctx = CreateContext();
        var handler = new CreateExerciseCommandHandler(ctx, Trainer);

        var id = await handler.Handle(new CreateExerciseCommand
        {
            Title = "  Push-up  ",
            Description = "   ",
            ImageURL = "https://example.com/pushup.png"
        }, CancellationToken.None);

        var entity = await ctx.Exercises.FindAsync(id);
        Assert.NotNull(entity);
        Assert.Equal("Push-up", entity.Title);
        Assert.Null(entity.Description);
        Assert.Equal(TrainerId, entity.UserID);
        Assert.Equal(CenterId, entity.CenterID);
    }

    [Fact]
    public async Task Create_ShouldThrowNotFound_WhenCenterDoesNotExist()
    {
        using var ctx = CreateContext();
        var handler = new CreateExerciseCommandHandler(ctx, Trainer);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => handler.Handle(
            new CreateExerciseCommand { Title = "Squat", CenterID = 999 }, CancellationToken.None));
    }

    [Fact]
    public async Task Create_ShouldThrowUnauthorized_WhenNoCurrentUser()
    {
        using var ctx = CreateContext();
        var handler = new CreateExerciseCommandHandler(ctx, new FakeAppCurrentUser());

        await Assert.ThrowsAsync<MarketUnauthorizedException>(() => handler.Handle(
            new CreateExerciseCommand { Title = "Squat" }, CancellationToken.None));
    }

    [Fact]
    public void CreateValidator_ShouldRejectInvalidUrl()
    {
        var result = new CreateExerciseCommandValidator().Validate(
            new CreateExerciseCommand { Title = "Squat", VideoURL = "not-a-url" });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateExerciseCommand.VideoURL));
    }

    [Fact]
    public async Task Update_ShouldModifyExercise()
    {
        using var ctx = CreateContext();
        var exercise = NewExercise("Old title");
        ctx.Exercises.Add(exercise);
        await ctx.SaveChangesAsync();

        await new UpdateExerciseCommandHandler(ctx).Handle(new UpdateExerciseCommand
        {
            Id = exercise.ExerciseID,
            Title = " New title ",
            Description = "Updated"
        }, CancellationToken.None);

        var updated = await ctx.Exercises.AsNoTracking().FirstAsync(x => x.ExerciseID == exercise.ExerciseID);
        Assert.Equal("New title", updated.Title);
        Assert.Equal("Updated", updated.Description);
    }

    [Fact]
    public async Task Update_ShouldThrowNotFound_WhenMissing()
    {
        using var ctx = CreateContext();

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new UpdateExerciseCommandHandler(ctx)
            .Handle(new UpdateExerciseCommand { Id = 404, Title = "X" }, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_ShouldSoftDelete_AndHideFromList()
    {
        using var ctx = CreateContext();
        var exercise = NewExercise("Plank");
        ctx.Exercises.Add(exercise);
        await ctx.SaveChangesAsync();

        await new DeleteExerciseCommandHandler(ctx)
            .Handle(new DeleteExerciseCommand { Id = exercise.ExerciseID }, CancellationToken.None);

        var raw = await ctx.Exercises.IgnoreQueryFilters().AsNoTracking()
            .FirstAsync(x => x.ExerciseID == exercise.ExerciseID);
        Assert.True(raw.IsDeleted);

        var list = await new ListExercisesQueryHandler(ctx).Handle(new ListExercisesQuery(), CancellationToken.None);
        Assert.Equal(0, list.Total);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new GetExerciseByIdQueryHandler(ctx)
            .Handle(new GetExerciseByIdQuery { Id = exercise.ExerciseID }, CancellationToken.None));
    }

    [Fact]
    public async Task List_ShouldFilterAndPage()
    {
        using var ctx = CreateContext();
        ctx.Exercises.AddRange(
            NewExercise("Bench press"),
            NewExercise("Leg press"),
            NewExercise("Deadlift"),
            NewExercise("Shoulder press"));
        await ctx.SaveChangesAsync();

        var result = await new ListExercisesQueryHandler(ctx).Handle(new ListExercisesQuery
        {
            Search = "press",
            Paging = new PageRequest { Page = 1, PageSize = 2 }
        }, CancellationToken.None);

        Assert.Equal(3, result.Total);
        Assert.Equal(2, result.Items.Count);
        Assert.Equal("Bench press", result.Items[0].Title);
        Assert.Equal("Leg press", result.Items[1].Title);
        Assert.Equal("John Trainer", result.Items[0].TrainerName);
        Assert.Equal("Downtown Gym", result.Items[0].CenterName);
    }

    [Fact]
    public async Task List_ShouldFilterByMedia()
    {
        using var ctx = CreateContext();
        var withImage = NewExercise("Squat");
        withImage.ImageURL = "https://example.com/squat.png";
        var withVideo = NewExercise("Lunge");
        withVideo.VideoURL = "https://example.com/lunge.mp4";
        ctx.Exercises.AddRange(withImage, withVideo, NewExercise("Plank"));
        await ctx.SaveChangesAsync();

        var handler = new ListExercisesQueryHandler(ctx);
        var images = await handler.Handle(new ListExercisesQuery { HasImage = true }, CancellationToken.None);
        var noVideo = await handler.Handle(new ListExercisesQuery { HasVideo = false }, CancellationToken.None);

        Assert.Equal(["Squat"], images.Items.Select(x => x.Title));
        Assert.Equal(["Plank", "Squat"], noVideo.Items.Select(x => x.Title));
    }

    [Fact]
    public async Task List_ShouldSortByTitleDescending()
    {
        using var ctx = CreateContext();
        ctx.Exercises.AddRange(NewExercise("Burpee"), NewExercise("Squat"), NewExercise("Lunge"));
        await ctx.SaveChangesAsync();

        var result = await new ListExercisesQueryHandler(ctx)
            .Handle(new ListExercisesQuery { SortBy = "title_desc" }, CancellationToken.None);

        Assert.Equal(["Squat", "Lunge", "Burpee"], result.Items.Select(x => x.Title));
    }
}
