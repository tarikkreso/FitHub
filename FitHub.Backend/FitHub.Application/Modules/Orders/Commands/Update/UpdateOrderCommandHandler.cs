using FitHub.Domain.Entities.Store;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Update
{
    public class UpdateOrderCommandHandler(IAppDbContext ctx) : IRequestHandler<UpdateOrderCommand>
    {
        public async Task Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
        {
            var entity = await ctx.Orders.FirstOrDefaultAsync(x=>x.OrderID == request.OrderID && !x.IsDeleted, cancellationToken);

            if(entity is null)
            {
                throw new MarketNotFoundException($"Order with ID {request.OrderID} not found.");
            }

            if (request.Total.HasValue)
            {
                entity.Total = request.Total.Value;
            }
            if (!string.IsNullOrEmpty(request.Status))
            {
                entity.Status = request.Status;
            }
            if (request.UserID.HasValue)
            {
                entity.UserID = request.UserID.Value;
            }

            entity.Total = 0;

            foreach (var item in request.OrderItems)
            {
                var orderItem = entity.Items.First(x => x.OrderItemID == item.OrderItemID);

                orderItem.Quantity = item.Quantity ?? orderItem.Quantity;

                var product = await ctx.FitnessPlans
                    .FirstAsync(p => p.PlanID == orderItem.FitnessPlanID, cancellationToken);

                orderItem.SubTotal = product.Price * orderItem.Quantity;
                orderItem.Discount = 0;
                orderItem.Total = orderItem.SubTotal - orderItem.Discount ?? orderItem.Total;

                entity.Total += orderItem.Total;
            }
            await ctx.SaveChangesAsync(cancellationToken);
        }

        
    }
}
