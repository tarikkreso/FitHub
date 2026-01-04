using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Queries.GetById
{
    public class GetOrderByIdQueryHandler(IAppDbContext ctx) : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
    {
        public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await ctx.Orders
                .Where(x => x.OrderID == request.Id && !x.IsDeleted)
                .Select(x => new GetOrderByIdQueryDto
                {
                    OrderID = x.OrderID,
                    UserID = x.UserID,
                    CreatedAtUtc = x.CreatedAt,
                    CenterID = x.CenterID,
                    Total = x.Total,
                    Status = x.Status,
                    OrderItems=x.Items.Where(i=>i.IsDeleted==false).Select(
                        i=>new GetOrderItemByIdQueryDto
                        {
                            OrderID = i.OrderID,
                            FitnessPlanID=i.FitnessPlanID,
                            Quantity=i.Quantity,
                            UnitPrice=i.UnitPrice,
                            SubTotal=i.SubTotal,
                            Discount=i.Discount??0,
                            Total=i.Total
                        }).ToList()
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (entity is null)
            {
                throw new MarketNotFoundException($"Order with ID {request.Id} not found.");
            }
             return entity;
        }
    }
    
    
}
