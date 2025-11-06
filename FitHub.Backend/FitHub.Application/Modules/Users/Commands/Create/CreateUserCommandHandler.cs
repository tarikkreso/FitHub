using FitHub.Domain.Entities.Identity;
using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Create;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FitHub.Domain.Entities.Identity;

namespace FitHub.Application.Modules.Users.Commands.Create
{
    public class CreateUserCommandHandler(IAppDbContext context) : IRequestHandler<CreateUserCommand, int>
    {
        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var normalizedName = request.Name?.Trim();
            var normalizedSurname = request.Surname?.Trim();
            var normalizedEmail = request.Email?.Trim();

            var user = new FitHub.Domain.Entities.Identity.Users
            {
                Name = normalizedName,
                Surname = normalizedSurname,
                Email = normalizedEmail,
                PasswordHash = request.PasswordHash,
                Gender = request.Gender,
                CenterID = request.CenterID,
                RoleID = request.RoleID,
                PhoneNumber = request.PhoneNumber,
                Status = request.Status,
                Address = request.Address
            };

            context.Users.Add(user);
            await context.SaveChangesAsync(cancellationToken);

            return user.UserID;
        }
    }
}
