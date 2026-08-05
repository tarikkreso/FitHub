using FitHub.Application.Abstractions;
using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Blog.Reactions.Commands.Delete;
using FitHub.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Moq;
using ReactionEntity = FitHub.Domain.Entities.Blog.Reactions;

namespace FitHub.Tests.ReactionsTests.UnitTests
{
    public class ReactionsUnitTests
    {
        private const int AdminRoleId = 3;

        private DatabaseContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var fakeClock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider();
            return new DatabaseContext(options, fakeClock);
        }

        private static async Task<int> SeedReactionAsync(DatabaseContext context, int ownerUserId)
        {
            var reaction = new ReactionEntity
            {
                ReactionID = 0,
                BlogPostID = 1,
                UserID = ownerUserId,
                Type = "like",
                DateTimeAddedUTC = DateTime.UtcNow,
                BlogPost = null!,
                User = null!,
                IsDeleted = false
            };

            context.Reactions.Add(reaction);
            await context.SaveChangesAsync();
            return reaction.ReactionID;
        }

        [Fact]
        public async Task Handle_ShouldThrowUnauthorized_WhenDeletingAnotherUsersReaction()
        {
            // Arrange: the reaction belongs to user B, but user A attempts the delete.
            using var context = GetInMemoryDbContext();
            var reactionId = await SeedReactionAsync(context, ownerUserId: 20);

            var mockUser = new Mock<IAppCurrentUser>();
            mockUser.Setup(u => u.UserId).Returns(10);
            mockUser.Setup(u => u.RoleId).Returns(1);

            var handler = new DeleteReactionCommandHandler(context, mockUser.Object);

            // Act + Assert
            await Assert.ThrowsAsync<MarketUnauthorizedException>(() =>
                handler.Handle(new DeleteReactionCommand { Id = reactionId }, CancellationToken.None));

            var reaction = await context.Reactions.FindAsync(reactionId);
            Assert.NotNull(reaction);
            Assert.False(reaction!.IsDeleted); // still intact
        }

        [Fact]
        public async Task Handle_ShouldSoftDelete_WhenOwnerDeletesOwnReaction()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var reactionId = await SeedReactionAsync(context, ownerUserId: 10);

            var mockUser = new Mock<IAppCurrentUser>();
            mockUser.Setup(u => u.UserId).Returns(10);
            mockUser.Setup(u => u.RoleId).Returns(1);

            var handler = new DeleteReactionCommandHandler(context, mockUser.Object);

            // Act
            await handler.Handle(new DeleteReactionCommand { Id = reactionId }, CancellationToken.None);

            // Assert
            var reaction = await context.Reactions.FindAsync(reactionId);
            Assert.NotNull(reaction);
            Assert.True(reaction!.IsDeleted);
        }

        [Fact]
        public async Task Handle_ShouldSoftDelete_WhenAdminDeletesAnotherUsersReaction()
        {
            // Arrange: admins may moderate any reaction.
            using var context = GetInMemoryDbContext();
            var reactionId = await SeedReactionAsync(context, ownerUserId: 20);

            var mockUser = new Mock<IAppCurrentUser>();
            mockUser.Setup(u => u.UserId).Returns(10);
            mockUser.Setup(u => u.RoleId).Returns(AdminRoleId);

            var handler = new DeleteReactionCommandHandler(context, mockUser.Object);

            // Act
            await handler.Handle(new DeleteReactionCommand { Id = reactionId }, CancellationToken.None);

            // Assert
            var reaction = await context.Reactions.FindAsync(reactionId);
            Assert.NotNull(reaction);
            Assert.True(reaction!.IsDeleted);
        }
    }
}
