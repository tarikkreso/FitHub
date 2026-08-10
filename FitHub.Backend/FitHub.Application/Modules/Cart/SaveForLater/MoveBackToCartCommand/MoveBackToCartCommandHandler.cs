using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Cart.SaveForLater.MoveBackToCartCommand
{
    public class MoveBackToCartCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<MoveBackToCartCommand, Unit>
    {
        public async Task<Unit> Handle(MoveBackToCartCommand request, CancellationToken cancellationToken)
        {
            var userID = user.UserId;

            var cartItem = await ctx.CartItems
                .Where(ci => ci.CartItemID == request.CartItemID && !ci.IsDeleted && ci.Cart.UserID == userID)
                .FirstOrDefaultAsync(cancellationToken);

            if (cartItem == null)
            {
                throw new MarketNotFoundException("Cart item not found");
            }

            if (!cartItem.IsSavedForLater)
            {
                throw new MarketConflictException("Cart item is already in the cart");
            }
            cartItem.IsSavedForLater = false;
            ctx.CartItems.Update(cartItem);
            await ctx.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
