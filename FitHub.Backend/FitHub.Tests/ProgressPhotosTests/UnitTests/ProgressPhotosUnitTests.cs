using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Admin.MediaAssets.Models;
using FitHub.Application.Modules.Admin.MediaAssets.Services;
using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Delete;
using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Update;
using FitHub.Application.Modules.Training.ProgressPhotos.Commands.Upload;
using FitHub.Application.Modules.Training.ProgressPhotos.Queries.Content;
using FitHub.Application.Modules.Training.ProgressPhotos.Queries.List;
using Microsoft.Extensions.Time.Testing;

namespace FitHub.Tests.ProgressPhotosTests.UnitTests;

public class ProgressPhotosUnitTests
{
    private static readonly DateTimeOffset Now = new(2026, 12, 6, 12, 0, 0, TimeSpan.Zero);
    private static readonly FakeAppCurrentUser Owner = new() { UserId = 5 };
    private static readonly FakeAppCurrentUser Stranger = new() { UserId = 6 };

    private sealed class FakeStorage : IMediaAssetStorage
    {
        private int _next;

        public Task<MediaAssetDto> UploadAsync(Stream content, string fileName, string contentType, long sizeBytes, string? category, CancellationToken ct)
            => Task.FromResult(new MediaAssetDto { Id = "asset" + ++_next, FileName = fileName, ContentType = contentType });

        public Task<MediaAssetContentDto> OpenReadAsync(string id, CancellationToken ct)
            => Task.FromResult(new MediaAssetContentDto(new MemoryStream([1, 2, 3]), "image/png", id + ".png"));

        public Task<IReadOnlyList<MediaAssetDto>> ListAsync(CancellationToken ct) => throw new NotSupportedException();
        public Task DeleteAsync(string id, CancellationToken ct) => throw new NotSupportedException();
        public Task<MediaOptimizationResultDto> OptimizeAsync(CancellationToken ct) => throw new NotSupportedException();
    }

    private static DatabaseContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<DatabaseContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new DatabaseContext(options, new FakeTimeProvider());
    }

    private static Task<int> UploadAsync(DatabaseContext ctx, IMediaAssetStorage storage, DateTime takenAt, string pose, decimal? weight)
        => new UploadProgressPhotoCommandHandler(ctx, Owner, storage, new FakeTimeProvider(Now)).Handle(new UploadProgressPhotoCommand
        {
            Content = new MemoryStream([1, 2, 3]),
            FileName = "photo.png",
            ContentType = "image/png",
            SizeBytes = 3,
            TakenAt = takenAt,
            Pose = pose,
            WeightKg = weight
        }, CancellationToken.None);

    [Fact]
    public async Task Upload_ShouldStoreFileAndPhotoForCurrentUser()
    {
        using var ctx = CreateContext();

        var id = await UploadAsync(ctx, new FakeStorage(), new DateTime(2026, 11, 1), "Front", 82.5m);

        var photo = await ctx.ProgressPhotos.SingleAsync(x => x.ProgressPhotoID == id);
        Assert.Equal(5, photo.UserID);
        Assert.Equal("asset1", photo.StorageKey);
        Assert.Equal(82.5m, photo.WeightKg);
    }

    [Fact]
    public void UploadValidator_ShouldRejectWrongTypeFutureDateAndWeight()
    {
        var result = new UploadProgressPhotoCommandValidator(new FakeTimeProvider(Now)).Validate(new UploadProgressPhotoCommand
        {
            Content = Stream.Null,
            ContentType = "application/pdf",
            SizeBytes = 100,
            TakenAt = Now.UtcDateTime.AddDays(10),
            Pose = "Front",
            WeightKg = 10
        });

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UploadProgressPhotoCommand.ContentType));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UploadProgressPhotoCommand.TakenAt));
        Assert.Contains(result.Errors, e => e.PropertyName == nameof(UploadProgressPhotoCommand.WeightKg));
    }

    [Fact]
    public async Task List_ShouldReturnOnlyOwnPhotos_FilteredAndSorted()
    {
        using var ctx = CreateContext();
        var storage = new FakeStorage();
        await UploadAsync(ctx, storage, new DateTime(2026, 9, 1), "Front", 90);
        await UploadAsync(ctx, storage, new DateTime(2026, 10, 1), "Side", 87);
        await UploadAsync(ctx, storage, new DateTime(2026, 11, 1), "Front", 84);

        var handler = new ListMyProgressPhotosQueryHandler(ctx, Owner);
        var front = await handler.Handle(new ListMyProgressPhotosQuery { Pose = "Front", OldestFirst = true }, CancellationToken.None);
        var stranger = await new ListMyProgressPhotosQueryHandler(ctx, Stranger).Handle(new ListMyProgressPhotosQuery(), CancellationToken.None);

        Assert.Equal([90m, 84m], front.Items.Select(x => x.WeightKg!.Value));
        Assert.Equal(0, stranger.Total);
    }

    [Fact]
    public async Task OtherUsers_CannotReadUpdateOrDeletePhoto()
    {
        using var ctx = CreateContext();
        var storage = new FakeStorage();
        var id = await UploadAsync(ctx, storage, new DateTime(2026, 11, 1), "Back", null);

        await Assert.ThrowsAsync<MarketNotFoundException>(() => new GetProgressPhotoContentQueryHandler(ctx, Stranger, storage)
            .Handle(new GetProgressPhotoContentQuery { Id = id }, CancellationToken.None));
        await Assert.ThrowsAsync<MarketNotFoundException>(() => new UpdateProgressPhotoCommandHandler(ctx, Stranger)
            .Handle(new UpdateProgressPhotoCommand { Id = id, TakenAt = new DateTime(2026, 11, 2), Pose = "Front" }, CancellationToken.None));
        await Assert.ThrowsAsync<MarketNotFoundException>(() => new DeleteProgressPhotoCommandHandler(ctx, Stranger)
            .Handle(new DeleteProgressPhotoCommand { Id = id }, CancellationToken.None));

        var content = await new GetProgressPhotoContentQueryHandler(ctx, Owner, storage)
            .Handle(new GetProgressPhotoContentQuery { Id = id }, CancellationToken.None);
        Assert.Equal("image/png", content.ContentType);
    }

    [Fact]
    public async Task Delete_ShouldSoftDeleteOwnPhoto()
    {
        using var ctx = CreateContext();
        var id = await UploadAsync(ctx, new FakeStorage(), new DateTime(2026, 11, 1), "Front", null);

        await new DeleteProgressPhotoCommandHandler(ctx, Owner).Handle(new DeleteProgressPhotoCommand { Id = id }, CancellationToken.None);

        Assert.True((await ctx.ProgressPhotos.IgnoreQueryFilters().SingleAsync()).IsDeleted);
    }
}
