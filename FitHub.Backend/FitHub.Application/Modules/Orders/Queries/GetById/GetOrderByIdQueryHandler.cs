using FitHub.Domain.Entities.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Queries.GetById
{
    public class GetOrderByIdQueryHandler(IAppDbContext ctx, IAppCurrentUser user) : IRequestHandler<GetOrderByIdQuery, GetOrderByIdQueryDto>
    {
        public async Task<GetOrderByIdQueryDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var query = ctx.Orders
                .AsNoTracking() 
                .Include(x => x.Center) 
                .Include(x => x.Items) 
                .Where(x => x.OrderID == request.Id)
                .Where(x => !x.IsDeleted);

            var orderEntity = await query.FirstOrDefaultAsync(cancellationToken);

            if (orderEntity == null)
            {
                throw new KeyNotFoundException($"Narudžba nije pronađena.");
            }

            if (orderEntity.UserID != user.UserId)
            {
                throw new UnauthorizedAccessException("Nemate pristup ovoj narudžbi.");
            }

            var dto = new GetOrderByIdQueryDto
            {
                OrderID = orderEntity.OrderID,
                CreatedAt = orderEntity.CreatedAt,
                Status = orderEntity.Status,
                TotalAmount = orderEntity.TotalAmount,

                CenterID = orderEntity.CenterID,

                FirstName = orderEntity.FirstName,
                LastName = orderEntity.LastName,
                Email = orderEntity.Email,
                Address = orderEntity.Address,
                City = orderEntity.City,
                ZipCode = orderEntity.ZipCode,
                Country = orderEntity.Country,

                Items = orderEntity.Items.Select(i => new GetOrderItemDto
                {
                    OrderItemID = i.OrderItemID,
                    FitnessPlanID = i.FitnessPlanID,
                    PlanTitle = ctx.FitnessPlans
                                   .Where(p => p.PlanID == i.FitnessPlanID)
                                   .Select(p => p.Title)
                                   .FirstOrDefault() ?? "Nepoznat/Obrisan Plan",
                    Quantity = i.Quantity,
                    UnitPrice = i.Price,
                    TotalLineAmount = i.Quantity * i.Price
                }).ToList()
            };

            return dto;
        }
    }
    
    
}
