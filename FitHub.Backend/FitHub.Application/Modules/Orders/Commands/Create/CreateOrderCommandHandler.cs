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
                Total = request.Total,
                Status = request.Status,
                IsDeleted=false
            };

            await ctx.Orders.AddAsync(entity, cancellationToken);
            return await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
