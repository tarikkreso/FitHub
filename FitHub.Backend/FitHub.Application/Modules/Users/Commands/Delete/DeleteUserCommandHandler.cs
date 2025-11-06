using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Delete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Commands.Delete
{
    public class DeleteUserCommandHandler(IAppDbContext context, IAppCurrentUser appCurrentUser)
      : IRequestHandler<DeleteUserCommand, Unit>
    {
        public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            if (appCurrentUser.UserId is null)
                throw new MarketBusinessRuleException("123", "Not authenticated.");

            var user = await context.Users
                .FirstOrDefaultAsync(x => x.UserID == request.Id, cancellationToken);

            if (user is null)
                throw new MarketNotFoundException("User not found.");

            context.Users.Remove(user);
            await context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}
