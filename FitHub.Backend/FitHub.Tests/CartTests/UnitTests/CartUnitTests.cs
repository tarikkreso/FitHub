using FitHub.Application.Abstractions;
using FitHub.Application.Common.Exceptions;
using FitHub.Application.Modules.Cart.Commands.DeleteFromCart;
using FitHub.Application.Modules.Cart.SaveForLater.MoveBackToCartCommand;
using FitHub.Application.Modules.Cart.SaveForLater.SaveForLaterCommand;
using FitHub.Domain.Entities.Store;
using FitHub.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace FitHub.Tests.CartTests.UnitTests
{
    public class CartUnitTests
    {
        private DatabaseContext GetInMemoryDbContext()
        {
            var options = new DbContextOptionsBuilder<DatabaseContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var fakeClock = new Microsoft.Extensions.Time.Testing.FakeTimeProvider();
            return new DatabaseContext(options, fakeClock);
        }

        [Fact]
        public async Task DeleteFromCart_ShouldMarkItemAsDeleted_WhenItemExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var mockUser = new Mock<IAppCurrentUser>();
            mockUser.Setup(u => u.UserId).Returns(1);

            var cart = new Carts
            {
                CartID = 1,
                UserID = 1,
                IsDeleted = false
            };
            var cartItem = new CartItems
            {
                CartItemID = 10,
                CartID = 1,
                FitnessPlanID = 100,
                Quantity = 1,
                Price = 50.00m,
                IsDeleted = false
            };

            context.Carts.Add(cart);
            context.CartItems.Add(cartItem);
            await context.SaveChangesAsync();

            var handler = new DeleteFromCartCommandHandler(context, mockUser.Object);
            var command = new DeleteFromCartCommand { CartItemID = 10 };

            // Act
            var resultCartId = await handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.Equal(1, resultCartId);
            var updatedItem = await context.CartItems.FindAsync(10);
            Assert.NotNull(updatedItem);
            Assert.True(updatedItem.IsDeleted);
        }

        [Fact]
        public async Task DeleteFromCart_ShouldThrowNotFoundException_WhenCartDoesNotExist()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var mockUser = new Mock<IAppCurrentUser>();
            mockUser.Setup(u => u.UserId).Returns(1);

            var handler = new DeleteFromCartCommandHandler(context, mockUser.Object);
            var command = new DeleteFromCartCommand { CartItemID = 999 };

            // Act & Assert
            await Assert.ThrowsAsync<MarketNotFoundException>(() =>
                handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task SaveForLater_ShouldMarkItemAsSavedForLater_WhenItemExists()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var cartItem = new CartItems
            {
                CartItemID = 5,
                CartID = 1,
                FitnessPlanID = 100,
                Quantity = 1,
                Price = 30.00m,
                IsSavedForLater = false,
                IsDeleted = false
            };

            context.CartItems.Add(cartItem);
            await context.SaveChangesAsync();

            var handler = new SaveForLaterCommandHandler(context);
            var command = new SaveForLaterCommand { CartItemID = 5 };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            var updatedItem = await context.CartItems.FindAsync(5);
            Assert.NotNull(updatedItem);
            Assert.True(updatedItem.IsSavedForLater);
        }

        [Fact]
        public async Task MoveBackToCart_ShouldMarkItemAsInCart_WhenItemIsSavedForLater()
        {
            // Arrange
            using var context = GetInMemoryDbContext();
            var cartItem = new CartItems
            {
                CartItemID = 6,
                CartID = 1,
                FitnessPlanID = 100,
                Quantity = 1,
                Price = 30.00m,
                IsSavedForLater = true,
                IsDeleted = false
            };

            context.CartItems.Add(cartItem);
            await context.SaveChangesAsync();

            var handler = new MoveBackToCartCommandHandler(context);
            var command = new MoveBackToCartCommand { CartItemID = 6 };

            // Act
            await handler.Handle(command, CancellationToken.None);

            // Assert
            var updatedItem = await context.CartItems.FindAsync(6);
            Assert.NotNull(updatedItem);
            Assert.False(updatedItem.IsSavedForLater);
        }
    }
}
