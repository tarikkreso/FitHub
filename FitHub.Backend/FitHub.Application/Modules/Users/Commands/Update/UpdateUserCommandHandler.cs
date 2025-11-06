using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Update;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Users.Commands.Update
{
    public sealed class UpdateUserCommandHandler(IAppDbContext ctx,IPasswordHasher<FitHub.Domain.Entities.Identity.Users> hasher)
            : IRequestHandler<UpdateUserCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            var entity = await ctx.Users
                .Where(x => x.UserID == request.Id)
                .FirstOrDefaultAsync(ct);

            if (entity is null)
                throw new MarketNotFoundException($"User (ID={request.Id}) not found.");

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var exists = await ctx.Users
                    .AnyAsync(x => x.UserID != request.Id && x.Email.ToLower() == request.Email.ToLower(), ct);

                if (exists)
                    throw new MarketConflictException("Email already exists.");

                entity.Email = request.Email.Trim();
            }

            entity.Name = request.Name ?? entity.Name;
            entity.Surname = request.Surname ?? entity.Surname;
            entity.CenterID = request.CenterID ?? entity.CenterID;
            entity.Gender = request.Gender ?? entity.Gender;
            entity.Status = request.Status ?? entity.Status;
            entity.Address = request.Address ?? entity.Address;
            entity.PhoneNumber = request.PhoneNumber ?? entity.PhoneNumber;
            entity.RoleID = request.RoleID ?? entity.RoleID;
            entity.BadgeID = request.BadgeID ?? entity.BadgeID;
            entity.Weight = request.Weight ?? entity.Weight;
            entity.Height = request.Height ?? entity.Height;
            entity.FitnessPlanTypeID = request.FitnessPlanTypeID ?? entity.FitnessPlanTypeID;
            if (!string.IsNullOrWhiteSpace(request.Password))
                entity.PasswordHash =hasher.HashPassword(null,request.Password);

            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
