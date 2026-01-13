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
            var order = await ctx.Orders
                 .FirstOrDefaultAsync(x => x.OrderID == request.OrderID && !x.IsDeleted, cancellationToken);

            if (order == null)
            {
                throw new KeyNotFoundException($"Narudžba sa ID-em {request.OrderID} nije pronađena.");
            }

            if (!string.IsNullOrEmpty(request.Status))
            {
                order.Status = request.Status;
            }

            if (!string.IsNullOrEmpty(request.FirstName)) order.FirstName = request.FirstName;
            if (!string.IsNullOrEmpty(request.LastName)) order.LastName = request.LastName;
            if (!string.IsNullOrEmpty(request.Address)) order.Address = request.Address;
            if (!string.IsNullOrEmpty(request.City)) order.City = request.City;
            if (!string.IsNullOrEmpty(request.ZipCode)) order.ZipCode = request.ZipCode;
            if (!string.IsNullOrEmpty(request.Country)) order.Country = request.Country;

            await ctx.SaveChangesAsync(cancellationToken);
        }

        
    }
}
