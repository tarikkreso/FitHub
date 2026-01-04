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
            var entity = await ctx.Orders
                .FirstOrDefaultAsync(o => o.OrderID == request.OrderID && !o.IsDeleted, cancellationToken);

            if (entity is null)
                throw new MarketNotFoundException($"Order with ID {request.OrderID} not found.");

            entity.IsDeleted = true;

            foreach (var item in entity.Items)
            {
                item.IsDeleted = true;
            }

            await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
