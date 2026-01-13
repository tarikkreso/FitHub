using FitHub.Domain.Entities.Identity;
using FitHub.Domain.Entities.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Create
{
    public sealed class CreateOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<CreateOrderCommand, int>
    {
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var cart = await ctx.Carts
                .Include(c => c.Items)
                .ThenInclude(i => i.FitnessPlan) 
                .FirstOrDefaultAsync(x => x.UserID == user.UserId && !x.IsDeleted, cancellationToken);

            if (cart == null) throw new Exception("Korpa ne postoji.");

            var activeItems = cart.Items
                .Where(i => !i.IsSavedForLater && !i.IsDeleted)
                .ToList();

            if (!activeItems.Any()) throw new Exception("Korpa je prazna.");

            var firstItemCenterId = activeItems.First().FitnessPlan.CenterID;

            bool hasMixedCenters = activeItems.Any(x => x.FitnessPlan.CenterID != firstItemCenterId);

            if (hasMixedCenters)
            {
                throw new Exception("Greška: U jednoj narudžbi možete kupovati samo planove iz istog fitness centra. Molimo uklonite artikle drugih centara.");
            }

            var newOrder = new Domain.Entities.Store.Orders
            {
                UserID = user.UserId ?? 0,
                CenterID = firstItemCenterId,
                CreatedAt = DateTime.UtcNow,
                Status = "Completed",

                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Address = request.Address,
                City = request.City,
                ZipCode = request.ZipCode,
                Country = request.Country,

                TotalAmount = activeItems.Sum(x => x.Price * x.Quantity)
            };

            foreach (var cartItem in activeItems)
            {
                newOrder.Items.Add(new OrderItems
                {
                    FitnessPlanID = cartItem.FitnessPlanID,
                    Quantity = cartItem.Quantity,
                    Price = cartItem.Price
                });
            }

            ctx.Orders.Add(newOrder);
            ctx.CartItems.RemoveRange(activeItems); 

            await ctx.SaveChangesAsync(cancellationToken);

            return newOrder.OrderID;
        }
    }
}
