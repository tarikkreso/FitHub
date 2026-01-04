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
                throw new ValidationException($"Order with ID {request.OrderID} not found.");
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
            await ctx.SaveChangesAsync(cancellationToken);
        }
    }
}
