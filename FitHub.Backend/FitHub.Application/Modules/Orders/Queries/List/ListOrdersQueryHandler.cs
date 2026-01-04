using FitHub.Application.Modules.Users.Queries.List;
using FitHub.Application.Modules.Workout.FitnessPlans.Queries.List;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Queries.List
{
    public sealed class ListOrdersQueryHandler(IAppDbContext ctx) : IRequestHandler<ListOrdersQuery, PageResult<ListOrdersQueryDto>>
    {
        public async Task<PageResult<ListOrdersQueryDto>> Handle(ListOrdersQuery request, CancellationToken ct)
        {
            var q = ctx.Orders.AsNoTracking();

            if (request.UserID is not null)
            {
                q = q.Where(x => x.UserID==request.UserID);
            }
            if(!string.IsNullOrWhiteSpace(request.Status))
            {
                q = q.Where(x => x.Status.Contains(request.Status));
            }
            if(request.CenterID is not null)
            {
                q = q.Where(x => x.CenterID == request.CenterID);
            }


            var projectedQuery = q.Where(x => x.IsDeleted == false).OrderBy(x => x.OrderID)
                .Select(x => new ListOrdersQueryDto
                {
                    OrderID = x.OrderID,
                    CreatedAtUtc = x.CreatedAt,
                    UserID = x.UserID,
                    CenterID = x.CenterID,
                    Total = x.Total,
                    Status = x.Status,
                    OrderItems = x.Items.Where(i => !i.IsDeleted).Select(
                        x => new GetOrderItemsQueryDto
                        {
                            OrderID = x.OrderID,
                            FitnessPlanID=x.FitnessPlanID,
                            UnitPrice=x.UnitPrice,
                            Quantity=x.Quantity,
                            Discount=x.Discount??0,
                            SubTotal=x.SubTotal,
                            Total=x.Total

                        }).ToList()
                });

            return await PageResult<ListOrdersQueryDto>.FromQueryableAsync(projectedQuery, request.Paging, ct);
        }
    }
    
}

