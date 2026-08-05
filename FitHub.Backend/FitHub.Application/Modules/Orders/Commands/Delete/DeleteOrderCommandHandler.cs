using FitHub.Application.Common.Interfaces; // Adjust namespace for IAppCurrentUser
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Orders.Commands.Delete
{
    public class DeleteOrderCommandHandler(IAppDbContext ctx, IAppCurrentUser appCurrentUser) : IRequestHandler<DeleteOrderCommand>
    {
        public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            if (appCurrentUser.UserId is null)
                throw new MarketUnauthorizedException("Authentication is required.");

            var order = await ctx.Orders
                .FirstOrDefaultAsync(x => x.OrderID == request.OrderID, cancellationToken);

            bool isAdmin = appCurrentUser.RoleId == 3; 

            if (order == null || (order.UserID != appCurrentUser.UserId && !isAdmin))
            {
                throw new MarketNotFoundException($"Order with ID {request.OrderID} does not exist.");
            }

            if (order.IsDeleted)
            {
                // Genuine state conflict rather than a plain rule violation.
                throw new MarketBusinessRuleException("order.already_deleted", "Order is already deleted.",
                    statusCode: 409);
            }

            order.IsDeleted = true;

            await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
