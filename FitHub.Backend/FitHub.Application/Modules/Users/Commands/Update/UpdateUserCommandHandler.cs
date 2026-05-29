using FitHub.Application.Modules.Catalog.ProductCategories.Commands.Update;
using FitHub.Application.Common.Interfaces; // Dodano za IAppCurrentUser
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace FitHub.Application.Modules.Users.Commands.Update
{
    public sealed class UpdateUserCommandHandler(
        IAppDbContext ctx,
        IAppCurrentUser currentUser) 
            : IRequestHandler<UpdateUserCommand, Unit>
    {
        public async Task<Unit> Handle(UpdateUserCommand request, CancellationToken ct)
        {
            bool isSelfUpdate = currentUser.UserId == request.Id;
            
            // Adjust role check to your implementation (e.g., currentUser.IsAdmin)
            bool isAdmin = currentUser.RoleId != null && currentUser.RoleId==3;

            // If user edits someone else's profile and is not admin, reject request
            if (!isSelfUpdate && !isAdmin)
            {
                throw new MarketUnauthorizedException("You cannot update another user's profile.");
            }

            var entity = await ctx.Users
                .Where(x => x.UserID == request.Id && !x.IsDeleted)
                .FirstOrDefaultAsync(ct);

            if (entity is null)
                throw new MarketNotFoundException($"User (ID={request.Id}) not found.");

            if (request.RoleID.HasValue || !string.IsNullOrWhiteSpace(request.Status) || request.CenterID.HasValue)
            {
                if (!isAdmin)
                {
                    throw new MarketUnauthorizedException("Only administrators can change roles, statuses and centers.");
                }
                else
                {
                    var previousRoleId = entity.RoleID;
                    entity.RoleID = request.RoleID ?? entity.RoleID;
                    entity.Status = request.Status ?? entity.Status;
                    entity.CenterID = request.CenterID ?? entity.CenterID;
                    if (previousRoleId != entity.RoleID)
                    {
                        entity.TokenVersion = (entity.TokenVersion ?? 0) + 1;
                    }
                }
            }

            if (!string.IsNullOrWhiteSpace(request.Email))
            {
                var normalizedEmail = request.Email.Trim().ToLowerInvariant();
                var exists = await ctx.Users
                    .AnyAsync(x => x.UserID != request.Id && !x.IsDeleted && x.Email == normalizedEmail, ct);

                if (exists)
                    throw new MarketConflictException("Email already exists.");

                entity.Email = normalizedEmail;
            }

            entity.Name = request.Name?.Trim() ?? entity.Name;
            entity.Surname = request.Surname?.Trim() ?? entity.Surname;
            entity.Gender = request.Gender ?? entity.Gender;
            entity.Address = request.Address?.Trim() ?? entity.Address;
            entity.PhoneNumber = request.PhoneNumber?.Trim() ?? entity.PhoneNumber;
            entity.BadgeID = request.BadgeID ?? entity.BadgeID;
            entity.Weight = request.Weight ?? entity.Weight;
            entity.Height = request.Height ?? entity.Height;
            entity.FitnessPlanTypeID = request.FitnessPlanTypeID ?? entity.FitnessPlanTypeID;

            await ctx.SaveChangesAsync(ct);

            return Unit.Value;
        }
    }
}
