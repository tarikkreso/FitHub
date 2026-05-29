using FitHub.Application.Common.Interfaces; // Adjust namespace if needed
using Microsoft.AspNetCore.Identity; // Often needed for IPasswordHasher
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Commands.Create
{
    
    public class CreateUserCommandHandler(
        IAppDbContext context, 
        IPasswordHasher<FitHub.Domain.Entities.Identity.Users> hasher) : IRequestHandler<CreateUserCommand, int>
    {
        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var normalizedName = request.Name?.Trim();
            var normalizedSurname = request.Surname?.Trim();
            var normalizedEmail = request.Email?.Trim().ToLowerInvariant();

            var user = new FitHub.Domain.Entities.Identity.Users
            {
                Name = normalizedName,
                Surname = normalizedSurname,
                Email = normalizedEmail,
                PasswordHash = string.Empty,
                
                Gender = request.Gender,
                CenterID = request.CenterID,
                RoleID = request.RoleID,
                PhoneNumber = request.PhoneNumber,
                Status = request.Status,
                Address = request.Address,
                IsDeleted = false
            };
            user.PasswordHash = hasher.HashPassword(user, request.Password);

            context.Users.Add(user);
            await context.SaveChangesAsync(cancellationToken);

            return user.UserID;
        }
    }
}
