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

            if (string.IsNullOrWhiteSpace(normalizedName))
                throw new ValidationException("Name is required.");

            var normalizedSurname = request.Surname?.Trim();

            if (string.IsNullOrWhiteSpace(normalizedSurname))
                throw new ValidationException("Surname is required.");

            var normalizedEmail = request.Email?.Trim();

            if (string.IsNullOrWhiteSpace(normalizedEmail))
                throw new ValidationException("Email is required.");

            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");

            if (!emailRegex.IsMatch(normalizedEmail))
                throw new ValidationException("Invalid email format.");

            var user = new FitHub.Domain.Entities.Identity.Users
            {
                UserID = request.UserID,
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
