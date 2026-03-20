using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Delete
{
    public class DeleteOrderCommandHandler(IAppDbContext ctx) : IRequestHandler<DeleteOrderCommand>
    {
        public async Task Handle(DeleteOrderCommand request, CancellationToken cancellationToken)
        {
            var order = await ctx.Orders
                .FirstOrDefaultAsync(x => x.OrderID == request.OrderID, cancellationToken);

            if (order == null)
            {
                throw new KeyNotFoundException($"Order with ID {request.OrderID} does not exist.");
            }

            if (order.IsDeleted)
            {
                throw new Exception("Order already deleted.");
            }

            order.IsDeleted = true;

            await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
