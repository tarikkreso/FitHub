using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Cart.SaveForLater.SaveForLaterCommand
{
    public class SaveForLaterCommandHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<SaveForLaterCommand, Unit>
    {
        public async Task<Unit> Handle(SaveForLaterCommand request, CancellationToken cancellationToken)
        {
            var userID = user.UserId;

            var cartItem = await ctx.CartItems
                .Where(ci => ci.CartItemID == request.CartItemID && !ci.IsDeleted && ci.Cart.UserID == userID)
                .FirstOrDefaultAsync(cancellationToken);

            if(cartItem == null)
            {
                throw new MarketNotFoundException("Cart item not found");
            }

            if(cartItem.IsSavedForLater)
            {
                throw new MarketConflictException("Cart item is already saved for later");
            }

            cartItem.IsSavedForLater = true;
            ctx.CartItems.Update(cartItem);
            await ctx.SaveChangesAsync(cancellationToken);
            return Unit.Value;
        }
    }
}
