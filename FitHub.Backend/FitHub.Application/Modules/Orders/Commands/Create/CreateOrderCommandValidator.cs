using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Create
{
    public sealed class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
    {
        private readonly IAppDbContext _ctx;

        public CreateOrderCommandValidator(IAppDbContext ctx)
        {
            _ctx = ctx;

            RuleFor(x => x.UserID).GreaterThan(0).MustAsync(UserExists).WithMessage("User does not exist");
            RuleFor(x => x.CenterID).GreaterThan(0).MustAsync(CenterExists).WithMessage("Center does not exist");
            RuleFor(x=>x.OrderItems).NotEmpty().WithMessage("Order must have at least one item");
        }

        private async Task<bool> UserExists(int userId, CancellationToken cancellationToken)
        {
            return await _ctx.Users.AnyAsync(u => u.UserID == userId && !u.IsDeleted, cancellationToken);
        }

        private async Task<bool> CenterExists(int centerID, CancellationToken cancellationToken)
        {
            return await _ctx.FitnessCenters.AnyAsync(c => c.CenterID == centerID && !c.IsDeleted, cancellationToken);
        }
    }
}
