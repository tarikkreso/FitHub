using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Cart.Commands.AddToCart
{
    public class AddToCartCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<AddToCartCommand, int>
    {
        public async Task<int> Handle(AddToCartCommand request, CancellationToken cancellationToken)
        {
            var  userID = user.UserId;
            var CenterID = ctx.Users.Where(x=>x.UserID == userID).Select(x => x.CenterID).FirstOrDefault();

            var cart=ctx.Carts
                .Where(x => x.UserID == userID && !x.IsDeleted)
                .FirstOrDefault();

            if (cart is null)
            {
                cart = new Domain.Entities.Store.Carts
                {
                    UserID = userID ?? 0,
                    IsDeleted = false,
                    CreatedAt = DateTime.UtcNow,
                    CenterID = CenterID,
                    Items = [],
                    SubTotal=0
                };
                await ctx.Carts.AddAsync(cart, cancellationToken);
            }
            
            var cartItem = new Domain.Entities.Store.CartItems
            {
                FitnessPlanID = request.FitnessPlanID,
                Quantity = request.Quantity,
                CartID = cart.CartID,
                IsDeleted = false,
                Price = ctx.FitnessPlans
                            .Where(x => x.PlanID == request.FitnessPlanID)
                            .Select(x =>(decimal) x.Price)
                            .FirstOrDefault()
            };

            cart.Items.Add(cartItem);
            await ctx.CartItems.AddAsync(cartItem, cancellationToken);

            cart.SubTotal = cart.Items.Where(i => !i.IsDeleted).Sum(i => i.Price * i.Quantity);

            await ctx.SaveChangesAsync(cancellationToken);

            return cart.CartID;
        }
    }
}
