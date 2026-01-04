using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Create
{
    public sealed class CreateOrderCommandHandler(IAppDbContext ctx) : IRequestHandler<CreateOrderCommand, int>
    {
        public async Task<int> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var entity=new FitHub.Domain.Entities.Store.Orders
            {
                UserID = request.UserID,
                CreatedAt = request.CreatedAtUtc,
                CenterID = request.CenterID,
                Total = 0,
                Status = request.Status,
                IsDeleted=false
            };
            await ctx.Orders.AddAsync(entity,cancellationToken);
            await ctx.SaveChangesAsync(cancellationToken);

            foreach (var item in request.OrderItems)
            {
                var product = await ctx.FitnessPlans.FirstOrDefaultAsync(fp => fp.PlanID == item.FitnessPlanID, cancellationToken);
                
                var subtotal = product!.Price * item.Quantity;
                var discount = 0;
                var total = subtotal - discount;

                var orderItem = new FitHub.Domain.Entities.Store.OrderItems
                {
                    FitnessPlanID = item.FitnessPlanID,
                    Quantity = item.Quantity,
                    IsDeleted = false,
                    OrderID= entity.OrderID,
                    UnitPrice = product.Price,
                    SubTotal = subtotal,
                    Discount = discount,
                    Total = total
                };
                ctx.OrderItems.Add(orderItem);
                entity.Total += total;
            }

   
            return await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
